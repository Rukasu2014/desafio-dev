namespace Cnab.Database.Contracts.Entities;

public class Store
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal Balance { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = [];
}
