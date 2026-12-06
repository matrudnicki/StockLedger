using StockLedger.Contracts;
using StockLedger.Core;

namespace StockLedger.Api.Mapping;

/// <summary>
/// Zamienia kontrahenta z modelu na DTO.
/// </summary>
public static class ContractorMapper
{
    /// <summary>Tworzy DTO kontrahenta</summary>
    public static ContractorDto ToDto(Contractor contractor)
    {
        return new ContractorDto
        {
            TaxId = contractor.TaxId,
            Name = contractor.Name,
            Type = contractor.Type.ToString(),
            Email = contractor.Email
        };
    }
}