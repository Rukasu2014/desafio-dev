namespace Cnab.Api.Contracts.Responses;

public class ImportCnabResponse
{
    public bool Success { get; set; }
    public int TransactionsImported { get; set; }
    public string? Message { get; set; }
}
