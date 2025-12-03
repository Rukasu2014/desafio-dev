using Microsoft.AspNetCore.Http;

namespace Cnab.Api.Contracts.Requests;

public class ImportCnabRequest
{
    public IFormFile File { get; set; } = null!;
}
