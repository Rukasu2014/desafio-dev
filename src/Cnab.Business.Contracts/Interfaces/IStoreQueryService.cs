using Cnab.Business.Contracts.Dtos;

namespace Cnab.Business.Contracts.Interfaces;

public interface IStoreQueryService
{
    Task<IEnumerable<StoreWithBalanceDto>> GetAllStoresWithBalanceAsync();
    Task<StoreDetailDto?> GetStoreDetailAsync(int storeId);
}

public class StoreWithBalanceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public int TransactionCount { get; set; }
}

public class StoreDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public List<TransactionDetailDto> Transactions { get; set; } = [];
}

public class TransactionDetailDto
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
