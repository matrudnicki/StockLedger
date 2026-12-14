namespace StockLedger.Core;

/// <summary>Zamienia stan systemu na dane do pliku i odtwarza stan z tych danych</summary>
internal static class WarehouseDataMapper
{
    /// <summary>Zbiera z systemu wszystko, co trzeba zapisać</summary>
    public static StoreData ToData(WarehouseSystem system)
    {
        var data = new StoreData();

        foreach (var product in system.Products)
        {
            data.Products.Add(ToData(product));
        }

        foreach (var warehouse in system.Warehouses)
        {
            data.Warehouses.Add(ToData(warehouse));
        }

        foreach (var contractor in system.Contractors)
        {
            data.Contractors.Add(ToData(contractor));
        }

        foreach (var document in system.Documents)
        {
            data.Documents.Add(ToData(document));
        }

        foreach (var document in system.PostedDocuments)
        {
            data.PostingOrder.Add(document.Id);
        }

        foreach (var stocktake in system.Stocktakes)
        {
            data.Stocktakes.Add(ToData(stocktake));
        }

        return data;
    }
    /// <summary>
    /// Odtwarza system z danych: tworzy katalog, magazyny i kontrahentów,
    /// a potem księguje dokumenty jeszcze raz w oryginalnej kolejności
    /// </summary>
    public static WarehouseSystem ToSystem(StoreData data)
    {
        var system = new WarehouseSystem();

        foreach (var product in data.Products)
        {
            system.AddProduct(CreateProduct(product));
        }

        foreach (var warehouse in data.Warehouses)
        {
            AddWarehouse(system, warehouse);
        }

        foreach (var contractor in data.Contractors)
        {
            system.AddContractor(new Contractor(contractor.Name, contractor.Type, contractor.TaxId, contractor.Email));
        }

        foreach (var document in data.Documents)
        {
            AddDocument(system, document);
        }

        PostInOriginalOrder(system, data);
        CancelCancelledDocuments(system, data);

        foreach (var stocktake in data.Stocktakes)
        {
            AddStocktake(system, stocktake);
        }
        
        // Na końcu, bo PZ nie przyjmuje wycofanych towarów, a w historii mogły zostać przyjęte przed wycofaniem.
        DeactivateInactiveProducts(system, data);

        return system;
    }
    private static ProductData ToData(Product product)
    {
        return new ProductData
        {
            Sku = product.Sku,
            Name = product.Name,
            Category = product.Category,
            Unit = product.Unit,
            UnitWeightKg = product.UnitWeightKg,
            ListPrice = product.ListPrice.Amount,
            MinStock = product.MinStock,
            TracksExpiry = product.TracksExpiry,
            Valuation = product.Valuation,
            IsActive = product.IsActive
        };
    }
    private static WarehouseData ToData(Warehouse warehouse)
    {
        var data = new WarehouseData { Code = warehouse.Code, Name = warehouse.Name };

        foreach (var zone in warehouse.Zones)
        {
            var zoneData = new ZoneData { Code = zone.Code, Name = zone.Name };
            foreach (var location in zone.Locations)
            {
                zoneData.Locations.Add(new LocationData { Code = location.Code, MaxLoadKg = location.MaxLoadKg });
            }
            data.Zones.Add(zoneData);
        }

        return data;
    }
    private static ContractorData ToData(Contractor contractor)
    {
        return new ContractorData
        {
            Name = contractor.Name,
            Type = contractor.Type,
            TaxId = contractor.TaxId,
            Email = contractor.Email
        };
    }
    private static DocumentData ToData(Document document)
    {
        var data = new DocumentData
        {
            Id = document.Id,
            Type = document.Prefix,
            Date = document.Date,
            Status = document.Status,
            Number = document.Number,
            ContractorTaxId = document.Contractor?.TaxId
        };

        foreach (var line in document.Lines)
        {
            data.Lines.Add(new DocumentLineData
            {
                Sku = line.Product.Sku,
                Quantity = line.Quantity.Value,
                UnitPrice = line.UnitPrice.Amount,
                LocationCode = line.Location?.FullCode,
                SourceLocationCode = line.SourceLocation?.FullCode,
                ExpiryDate = line.ExpiryDate
            });
        }

        return data;
    }
    private static Product CreateProduct(ProductData data)
    {
        var product = new Product(data.Sku, data.Name, data.Unit, data.UnitWeightKg,
            new Money(data.ListPrice), data.TracksExpiry, data.Valuation);
        product.Category = data.Category;
        product.MinStock = data.MinStock;
        return product;
    }
    private static void AddWarehouse(WarehouseSystem system, WarehouseData data)
    {
        var warehouse = system.AddWarehouse(data.Code, data.Name);

        foreach (var zoneData in data.Zones)
        {
            var zone = warehouse.AddZone(zoneData.Code, zoneData.Name);
            foreach (var location in zoneData.Locations)
            {
                zone.AddLocation(location.Code, location.MaxLoadKg);
            }
        }
    }
    private static void AddDocument(WarehouseSystem system, DocumentData data)
    {
        var document = CreateDocument(system, data);
        document.RestoreId(data.Id);

        foreach (var line in data.Lines)
        {
            document.AddLine(CreateLine(system, document, line));
        }
    }
    private static Document CreateDocument(WarehouseSystem system, DocumentData data)
    {
        if (data.Type == "PZ")
        {
            return system.CreateReceipt(data.Date, data.ContractorTaxId ?? string.Empty);
        }

        if (data.Type == "WZ")
        {
            return system.CreateIssue(data.Date, data.ContractorTaxId ?? string.Empty);
        }

        if (data.Type == "MM")
        {
            return system.CreateTransfer(data.Date);
        }

        if (data.Type == "PW")
        {
            return system.CreateInternalReceipt(data.Date);
        }

        if (data.Type == "RW")
        {
            return system.CreateInternalIssue(data.Date);
        }

        throw new InvalidDataException($"Nieznany rodzaj dokumentu w pliku danych: {data.Type}.");
    }
    private static DocumentLine CreateLine(WarehouseSystem system, Document document, DocumentLineData data)
    {
        var product = system.GetProduct(data.Sku);
        var quantity = new Quantity(data.Quantity, product.Unit);
        if (document.Prefix == "PZ" || document.Prefix == "PW")
        {
            var location = system.GetLocation(data.LocationCode ?? string.Empty);
            return DocumentLine.ForReceipt(product, quantity, new Money(data.UnitPrice), location, data.ExpiryDate);
        }
        if (document.Prefix == "WZ")
        {
            return DocumentLine.ForIssue(product, quantity);
        }
        if (document.Prefix == "RW")
        {
            return DocumentLine.ForWriteOff(product, quantity, system.GetLocation(data.SourceLocationCode ?? string.Empty));
        }
        var source = system.GetLocation(data.SourceLocationCode ?? string.Empty);
        var destination = system.GetLocation(data.LocationCode ?? string.Empty);
        return DocumentLine.ForTransfer(product, quantity, source, destination);
    }
    private static void PostInOriginalOrder(WarehouseSystem system, StoreData data)
    {
        foreach (var id in data.PostingOrder)
        {
            var document = system.PostDocument(id);
            document.RestoreNumber(FindDocumentData(data, id).Number);
        }
    }
    private static DocumentData FindDocumentData(StoreData data, Guid id)
    {
        foreach (var document in data.Documents)
        {
            if (document.Id == id)
            {
                return document;
            }
        }

        throw new InvalidDataException($"W pliku danych brakuje dokumentu {id}.");
    }
    private static void CancelCancelledDocuments(WarehouseSystem system, StoreData data)
    {
        foreach (var document in data.Documents)
        {
            if (document.Status == DocumentStatus.Cancelled)
            {
                system.GetDocument(document.Id).Cancel();
            }
        }
    }
    private static void DeactivateInactiveProducts(WarehouseSystem system, StoreData data)
    {
        foreach (var product in data.Products)
        {
            if (!product.IsActive)
            {
                system.GetProduct(product.Sku).Deactivate();
            }
        }
    }
    private static StocktakeData ToData(Stocktake stocktake)
    {
        var data = new StocktakeData
        {
            Id = stocktake.Id,
            Date = stocktake.Date,
            Status = stocktake.Status,
            WarehouseCode = stocktake.Warehouse.Code,
            LocationCode = stocktake.Location?.FullCode
        };

        foreach (var line in stocktake.Lines)
        {
            data.Lines.Add(new StocktakeLineData
            {
                Sku = line.Product.Sku,
                LocationCode = line.Location.FullCode,
                BookQuantity = line.BookQuantity.Value,
                UnitCost = line.UnitCost.Amount,
                ExpiryDate = line.ExpiryDate,
                CountedQuantity = line.CountedQuantity?.Value
            });
        }

        foreach (var document in stocktake.AdjustmentDocuments)
        {
            data.AdjustmentDocumentIds.Add(document.Id);
        }

        return data;
    }

    private static void AddStocktake(WarehouseSystem system, StocktakeData data)
    {
        var lines = new List<StocktakeLine>();
        foreach (var lineData in data.Lines)
        {
            lines.Add(CreateStocktakeLine(system, lineData));
        }

        Location? location = null;
        if (data.LocationCode is not null)
        {
            location = system.GetLocation(data.LocationCode);
        }

        var stocktake = new Stocktake(data.Date, system.GetWarehouse(data.WarehouseCode), location, lines);
        stocktake.RestoreId(data.Id);
        system.AddRestoredStocktake(stocktake);

        RestoreStocktakeStatus(system, stocktake, data);
    }

    private static StocktakeLine CreateStocktakeLine(WarehouseSystem system, StocktakeLineData data)
    {
        var product = system.GetProduct(data.Sku);
        var line = new StocktakeLine(product, system.GetLocation(data.LocationCode),
            new Quantity(data.BookQuantity, product.Unit), new Money(data.UnitCost), data.ExpiryDate);

        if (data.CountedQuantity is not null)
        {
            line.SetCountedQuantity(new Quantity(data.CountedQuantity.Value, product.Unit));
        }

        return line;
    }

    private static void RestoreStocktakeStatus(WarehouseSystem system, Stocktake stocktake, StocktakeData data)
    {
        if (data.Status == StocktakeStatus.Approved)
        {
            var adjustments = new List<Document>();
            foreach (var id in data.AdjustmentDocumentIds)
            {
                adjustments.Add(system.GetDocument(id));
            }
            stocktake.MarkApproved(adjustments);
        }

        if (data.Status == StocktakeStatus.Cancelled)
        {
            stocktake.Cancel();
        }
    }
}