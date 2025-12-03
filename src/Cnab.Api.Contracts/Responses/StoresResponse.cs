namespace Cnab.Api.Contracts.Responses;

public class StoresResponse
{
    public List<StoreResponse> Stores { get; set; } = [];
}

public class StoreResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public int TransactionCount { get; set; }
}

public class StoreDetailResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public List<TransactionResponse> Transactions { get; set; } = [];
}

public class TransactionResponse
{
    public int Id { get; set; }
    public int Type { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string Card { get; set; } = string.Empty;
    public TimeOnly Time { get; set; }
    public string TransactionTypeDescription { get; set; } = string.Empty;
    public char Sign { get; set; }
}
