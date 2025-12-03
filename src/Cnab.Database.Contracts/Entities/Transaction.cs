namespace Cnab.Database.Contracts.Entities;

public class Transaction
{
    public int Id { get; set; }
    public int StoreId { get; set; }
    public int Type { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string Card { get; set; } = string.Empty;
    public TimeOnly Time { get; set; }
    public string TransactionTypeDescription { get; set; } = string.Empty;
    public char Sign { get; set; }
    public DateTime CreatedAt { get; set; }

    public Store Store { get; set; } = null!;
}
