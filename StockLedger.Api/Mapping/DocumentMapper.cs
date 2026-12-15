using StockLedger.Contracts;
using StockLedger.Core;

namespace StockLedger.Api.Mapping;

/// <summary>
/// Zamienia dokument magazynowy (PZ, WZ, MM, PW, RW) na Dto
/// </summary>
public static class DocumentMapper
{
    /// <summary>
    /// Tworzy Dto dokumentu razem z liniami i listą kompletacyjną
    /// </summary>
    public static DocumentDto ToDto(Document document)
    {
        var dto = new DocumentDto
        {
            Id = document.Id,
            Number = document.Number,
            Type = document.Prefix,
            Status = document.Status.ToString(),
            Date = document.Date,
            ContractorTaxId = document.Contractor?.TaxId,
            ContractorName = document.Contractor?.Name,
            TotalValue = GetTotalValue(document)

        };

        for (int i = 0; i < document.Lines.Count; i++)
        {
            dto.Lines.Add(ToLineDto(document.Lines[i], i));
        }

        if (document.Prefix == "WZ")
        {
            AddPickList(dto, (IssueDocument)document);
        }

        return dto;
    }

    private static DocumentLineDto ToLineDto(DocumentLine line, int index)
    {
        return new DocumentLineDto
        {
            Index = index,
            Sku = line.Product.Sku,
            ProductName = line.Product.Name,
            Quantity = line.Quantity.Value,
            Unit = line.Quantity.Unit.ToString(),
            UnitPrice = line.UnitPrice.Amount,
            Value = line.Value.Amount,
            LocationCode = line.Location?.FullCode,
            SourceLocationCode = line.SourceLocation?.FullCode,
            ExpiryDate = line.ExpiryDate
        };
    }

    private static void AddPickList(DocumentDto dto, IssueDocument document)
    {
        // Results ma jeden wynik na każdą linię, w tej samej kolejności
        for (int i = 0; i < document.Results.Count; i++)
        {
            foreach (var part in document.Results[i].Parts)
            {
                dto.PickList.Add(new PickListItemDto
                {
                    LineIndex = i,
                    Sku = part.Lot.Product.Sku,
                    LotNumber = part.Lot.Number,
                    LocationCode = part.Lot.Location.FullCode,
                    Quantity = part.Quantity.Value,
                    Unit = part.Quantity.Unit.ToString(),
                    Cost = part.Cost.Amount
                });
            }
        }
    }

    private static decimal GetTotalValue(Document document)
    {
        if (document.Prefix == "PZ")
        {
            return ((ReceiptDocument)document).TotalValue.Amount;
        }
        
        if (document.Prefix == "PW")
        {
            return ((InternalReceiptDocument)document).TotalValue.Amount;
        }
        
        if (document.Prefix == "WZ")
        {
            return ((IssueDocument)document).TotalCost.Amount;
        }
        
        if (document.Prefix == "RW")
        {
            return ((InternalIssueDocument)document).TotalCost.Amount;
        }

        return 0;
    }
}