using Xunit;
using FluentAssertions;
using Cnab.Business.Services;
using Cnab.Database;
using Cnab.Database.Contracts.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cnab.Tests;

public class CnabImportServiceTests : IAsyncLifetime
{
    private CnabDbContext _dbContext = null!;
    private CnabImportService _importService = null!;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<CnabDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new CnabDbContext(options);
        await _dbContext.Database.EnsureCreatedAsync();
        _importService = new CnabImportService(_dbContext);
    }

    public async Task DisposeAsync()
    {
        await _dbContext.Database.EnsureDeletedAsync();
        _dbContext.Dispose();
    }

    private string CreateCnabLine(int type, string date, string amount, string owner = "JOÃO DA SILVA", string store = "LOJA A")
    {
        // Type(1) Date(8) Amount(10) CPF(11) Card(12) Time(6) Owner(14) Store(19) = 81 chars
        // Amount is in centavos (100ths of currency unit)
        var typePart = type.ToString();
        var datePart = date;  // 20250103 = 8 chars
        var amountPart = amount.PadLeft(10, '0');  // e.g., "1500000" becomes "0001500000" (1500000 centavos = 15000.00)
        var cpfPart = "12345678901";  // 11 chars
        var cardPart = "123456789012";  // 12 chars
        var timePart = "120220";  // 6 chars
        var ownerPart = (owner + " ").PadRight(14);  // 14 chars
        var storePart = store.PadRight(19);  // 19 chars

        return $"{typePart}{datePart}{amountPart}{cpfPart}{cardPart}{timePart}{ownerPart}{storePart}";
    }

    [Fact]
    public async Task ImportCnabFileAsync_WithValidData_ShouldImportTransactions()
    {
        // Arrange
        var cnabContent = CreateCnabLine(1, "20250103", "1500000");

        // Act
        var result = await _importService.ImportCnabFileAsync(cnabContent);

        // Assert
        result.Should().Be(1);
        _dbContext.Transactions.Should().HaveCount(1);
        _dbContext.Stores.Should().HaveCount(1);
    }

    [Fact]
    public async Task ImportCnabFileAsync_WithMultipleTransactions_ShouldCreateStoresAndTransactions()
    {
        // Arrange
        var line1 = CreateCnabLine(1, "20250103", "1500000");
        var line2 = CreateCnabLine(1, "20250104", "1000000");
        var line3 = CreateCnabLine(2, "20250105", "1200000");
        var line4 = CreateCnabLine(1, "20250106", "1500000", "MARIA DOS SANTOS", "LOJA B");

        var cnabContent = $"{line1}\n{line2}\n{line3}\n{line4}";

        // Act
        var result = await _importService.ImportCnabFileAsync(cnabContent);

        // Assert
        result.Should().Be(4);
        _dbContext.Transactions.Should().HaveCount(4);
        _dbContext.Stores.Should().HaveCount(2);
    }

    [Fact]
    public async Task ImportCnabFileAsync_ShouldCalculateBalanceCorrectly()
    {
        // Arrange
        var line1 = CreateCnabLine(1, "20250103", "1500000"); // +15000
        var line2 = CreateCnabLine(2, "20250105", "1200000"); // -12000
        var line3 = CreateCnabLine(4, "20250107", "1000000"); // +10000

        var cnabContent = $"{line1}\n{line2}\n{line3}";

        // Act
        await _importService.ImportCnabFileAsync(cnabContent);

        // Assert
        var store = _dbContext.Stores.First();
        // 15000 - 12000 + 10000 = 13000
        store.Balance.Should().Be(13000.00m);
    }

    [Fact]
    public async Task ImportCnabFileAsync_WithNegativeBalance_ShouldBeAllowed()
    {
        // Arrange
        var line1 = CreateCnabLine(2, "20250103", "1500000"); // -15000
        var line2 = CreateCnabLine(2, "20250104", "1200000"); // -12000

        var cnabContent = $"{line1}\n{line2}";

        // Act
        await _importService.ImportCnabFileAsync(cnabContent);

        // Assert
        var store = _dbContext.Stores.First();
        store.Balance.Should().Be(-27000.00m); // -(15000 + 12000)
    }

    [Fact]
    public async Task ImportCnabFileAsync_WithDuplicateStore_ShouldUseExistingStore()
    {
        // Arrange
        var existingStore = new Store
        {
            Name = "LOJA A",
            OwnerName = "JOÃO DA SILVA",
            Balance = 5000m,
            CreatedAt = DateTime.UtcNow
        };
        _dbContext.Stores.Add(existingStore);
        await _dbContext.SaveChangesAsync();

        var cnabContent = CreateCnabLine(1, "20250103", "1500000");

        // Act
        await _importService.ImportCnabFileAsync(cnabContent);

        // Assert
        _dbContext.Stores.Should().HaveCount(1);
        var updatedStore = _dbContext.Stores.First();
        updatedStore.Balance.Should().Be(20000.00m); // 5000 + 15000
    }

    [Fact]
    public async Task ImportCnabFileAsync_AllTransactionTypes_ShouldBeParsed()
    {
        // Arrange
        var lines = new List<string>();
        for (int i = 1; i <= 9; i++)
        {
            lines.Add(CreateCnabLine(i, "20250103", "1500000"));
        }
        var cnabContent = string.Join("\n", lines);

        // Act
        var result = await _importService.ImportCnabFileAsync(cnabContent);

        // Assert
        result.Should().Be(9);
        _dbContext.Transactions.Should().HaveCount(9);
    }
}
