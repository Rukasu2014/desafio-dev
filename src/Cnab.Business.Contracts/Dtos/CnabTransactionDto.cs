namespace Cnab.Business.Contracts.Dtos;

public class CnabTransactionDto
{
    public int Type { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string Card { get; set; } = string.Empty;
    public TimeOnly Time { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public string TransactionTypeDescription { get; set; } = string.Empty;
    public char Sign { get; set; }
}
