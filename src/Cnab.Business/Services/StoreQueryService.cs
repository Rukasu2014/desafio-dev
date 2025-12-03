using Cnab.Business.Contracts.Interfaces;
using Cnab.Database;
using Microsoft.EntityFrameworkCore;

namespace Cnab.Business.Services;

public class StoreQueryService : IStoreQueryService
{
    private readonly CnabDbContext _dbContext;

    public StoreQueryService(CnabDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<StoreWithBalanceDto>> GetAllStoresWithBalanceAsync()
    {
        return await _dbContext.Stores
            .AsNoTracking()
            .Select(s => new StoreWithBalanceDto
            {
                Id = s.Id,
                Name = s.Name,
                OwnerName = s.OwnerName,
                Balance = s.Balance,
                TransactionCount = s.Transactions.Count
            })
            .ToListAsync();
    }

    public async Task<StoreDetailDto?> GetStoreDetailAsync(int storeId)
    {
        var store = await _dbContext.Stores
            .AsNoTracking()
            .Include(s => s.Transactions.OrderByDescending(t => t.Date))
            .FirstOrDefaultAsync(s => s.Id == storeId);

        if (store == null)
            return null;

        return new StoreDetailDto
        {
            Id = store.Id,
            Name = store.Name,
            OwnerName = store.OwnerName,
            Balance = store.Balance,
            Transactions = store.Transactions
                .Select(t => new TransactionDetailDto
                {
                    Id = t.Id,
                    Type = t.Type,
                    Date = t.Date,
                    Amount = t.Amount,
                    Cpf = t.Cpf,
                    Card = t.Card,
                    Time = t.Time,
                    TransactionTypeDescription = t.TransactionTypeDescription,
                    Sign = t.Sign
                })
                .ToList()
        };
    }
}
