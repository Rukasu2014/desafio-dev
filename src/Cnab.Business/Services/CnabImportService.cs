using Cnab.Business.Contracts.Interfaces;
using Cnab.Business.Parsers;
using Cnab.Database;
using Cnab.Database.Contracts.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cnab.Business.Services;

public class CnabImportService : ICnabImportService
{
    private readonly CnabDbContext _dbContext;
    private readonly CnabParser _parser;

    public CnabImportService(CnabDbContext dbContext)
    {
        _dbContext = dbContext;
        _parser = new CnabParser();
    }

    public async Task<int> ImportCnabFileAsync(string fileContent)
    {
        var transactions = _parser.Parse(fileContent);
        var storesDict = new Dictionary<string, Store>();
        var transactionList = new List<Transaction>();

        foreach (var transactionDto in transactions)
        {
            var storeKey = $"{transactionDto.OwnerName}_{transactionDto.StoreName}";

            if (!storesDict.TryGetValue(storeKey, out var store))
            {
                store = await _dbContext.Stores.FirstOrDefaultAsync(s =>
                    s.Name == transactionDto.StoreName && s.OwnerName == transactionDto.OwnerName);

                if (store == null)
                {
                    store = new Store
                    {
                        Name = transactionDto.StoreName,
                        OwnerName = transactionDto.OwnerName,
                        Balance = 0,
                        CreatedAt = DateTime.UtcNow
                    };
                    _dbContext.Stores.Add(store);
                    await _dbContext.SaveChangesAsync();
                }

                storesDict[storeKey] = store;
            }

            var amount = transactionDto.Sign == '+' ? transactionDto.Amount : -transactionDto.Amount;
            store.Balance += amount;

            var transaction = new Transaction
            {
                StoreId = store.Id,
                Type = transactionDto.Type,
                Date = transactionDto.Date,
                Amount = transactionDto.Amount,
                Cpf = transactionDto.Cpf,
                Card = transactionDto.Card,
                Time = transactionDto.Time,
                TransactionTypeDescription = transactionDto.TransactionTypeDescription,
                Sign = transactionDto.Sign,
                CreatedAt = DateTime.UtcNow
            };

            transactionList.Add(transaction);
        }

        _dbContext.Transactions.AddRange(transactionList);
        await _dbContext.SaveChangesAsync();

        return transactionList.Count;
    }
}
