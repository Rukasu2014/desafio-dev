using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Cnab.Api.Contracts.Requests;
using Cnab.Api.Contracts.Responses;
using Cnab.Business.Contracts.Interfaces;

namespace Cnab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CnabController : ControllerBase
{
    private readonly ICnabImportService _cnabImportService;

    public CnabController(ICnabImportService cnabImportService)
    {
        _cnabImportService = cnabImportService;
    }

    /// <summary>
    /// Imports a CNAB file with financial transactions
    /// </summary>
    /// <remarks>
    /// Upload a CNAB file to import transactions.
    /// The file should contain one transaction per line with fixed-width fields according to CNAB specifications.
    /// </remarks>
    /// <param name="request">The request containing the CNAB file</param>
    /// <returns>The number of transactions imported</returns>
    [HttpPost("import")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ImportCnabResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ImportCnabResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ImportCnabResponse>> ImportCnab([FromForm] ImportCnabRequest request)
    {
        if (request.File == null || request.File.Length == 0)
        {
            return BadRequest(new ImportCnabResponse
            {
                Success = false,
                Message = "No file provided"
            });
        }

        try
        {
            using var reader = new StreamReader(request.File.OpenReadStream());
            var fileContent = await reader.ReadToEndAsync();

            var transactionsImported = await _cnabImportService.ImportCnabFileAsync(fileContent);

            return Ok(new ImportCnabResponse
            {
                Success = true,
                TransactionsImported = transactionsImported,
                Message = $"Successfully imported {transactionsImported} transactions"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ImportCnabResponse
            {
                Success = false,
                Message = $"Error importing file: {ex.Message}"
            });
        }
    }
}
