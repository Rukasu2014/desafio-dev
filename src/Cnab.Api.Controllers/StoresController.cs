using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Cnab.Api.Contracts.Responses;
using Cnab.Business.Contracts.Interfaces;

namespace Cnab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoresController : ControllerBase
{
    private readonly IStoreQueryService _storeQueryService;

    public StoresController(IStoreQueryService storeQueryService)
    {
        _storeQueryService = storeQueryService;
    }

    /// <summary>
    /// Gets all stores with their current balance
    /// </summary>
    /// <returns>A list of stores with balance information</returns>
    [HttpGet]
    [ProducesResponseType(typeof(StoresResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<StoresResponse>> GetStores()
    {
        var stores = await _storeQueryService.GetAllStoresWithBalanceAsync();

        var response = new StoresResponse
        {
            Stores = stores.Select(s => new StoreResponse
            {
                Id = s.Id,
                Name = s.Name,
                OwnerName = s.OwnerName,
                Balance = s.Balance,
                TransactionCount = s.TransactionCount
            }).ToList()
        };

        return Ok(response);
    }

    /// <summary>
    /// Gets detailed information about a specific store and its transactions
    /// </summary>
    /// <param name="id">The store ID</param>
    /// <returns>Detailed store information including all transactions</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(StoreDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StoreDetailResponse>> GetStoreDetail(int id)
    {
        var storeDetail = await _storeQueryService.GetStoreDetailAsync(id);

        if (storeDetail == null)
            return NotFound();

        var response = new StoreDetailResponse
        {
            Id = storeDetail.Id,
            Name = storeDetail.Name,
            OwnerName = storeDetail.OwnerName,
            Balance = storeDetail.Balance,
            Transactions = storeDetail.Transactions.Select(t => new TransactionResponse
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
            }).ToList()
        };

        return Ok(response);
    }
}
