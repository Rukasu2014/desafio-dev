namespace Cnab.Business.Contracts.Interfaces;

public interface ICnabImportService
{
    Task<int> ImportCnabFileAsync(string fileContent);
}
