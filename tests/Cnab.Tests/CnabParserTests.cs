using Xunit;
using FluentAssertions;
using Cnab.Business.Parsers;

namespace Cnab.Tests;

public class CnabParserTests
{
    private readonly CnabParser _parser = new();

    private string CreateCnabLine(int type, string date, string amount)
    {
        // Create a valid CNAB line with required fields
        // Type(1) Date(8) Amount(10) CPF(11) Card(12) Time(6) Owner(14) Store(19) = 81 chars
        // Amount is in centavos (100ths of currency unit)
        var typePart = type.ToString();
        var datePart = date;  // 20250103 = 8 chars
        var amountPart = amount.PadLeft(10, '0');  // e.g., "1500000" becomes "0001500000" (1500000 centavos = 15000.00)
        var cpfPart = "12345678901";  // 11 chars
        var cardPart = "123456789012";  // 12 chars
        var timePart = "120220";  // 6 chars
        var ownerPart = "JOÃO DA SILVA ".PadRight(14);  // 14 chars
        var storePart = "LOJA A".PadRight(19);  // 19 chars

        return $"{typePart}{datePart}{amountPart}{cpfPart}{cardPart}{timePart}{ownerPart}{storePart}";
    }

    [Fact]
    public void Parse_WithValidCnabLine_ShouldReturnTransaction()
    {
        // Arrange
        // Amount is in centavos, so 1500000 centavos = 15000.00
        var cnabLine = CreateCnabLine(1, "20250103", "1500000");

        // Act
        var result = _parser.Parse(cnabLine).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].Type.Should().Be(1);
        result[0].Amount.Should().Be(15000.00m);
    }

    [Fact]
    public void Parse_WithMultipleLines_ShouldReturnMultipleTransactions()
    {
        // Arrange
        var line1 = CreateCnabLine(1, "20250103", "1500000");
        var line2 = CreateCnabLine(2, "20250105", "1200000");
        var cnabContent = $"{line1}\n{line2}";

        // Act
        var result = _parser.Parse(cnabContent).ToList();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public void Parse_ShouldNormalizeAmount()
    {
        // Arrange
        var cnabLine = CreateCnabLine(1, "20250103", "123456789");

        // Act
        var result = _parser.Parse(cnabLine).First();

        // Assert
        result.Amount.Should().Be(1234567.89m);
    }

    [Fact]
    public void Parse_WithDebitType_ShouldHavePositiveSign()
    {
        // Arrange
        var cnabLine = CreateCnabLine(1, "20250103", "1500000");

        // Act
        var result = _parser.Parse(cnabLine).First();

        // Assert
        result.Sign.Should().Be('+');
        result.TransactionTypeDescription.Should().Be("Débito");
    }

    [Fact]
    public void Parse_WithBoletoType_ShouldHaveNegativeSign()
    {
        // Arrange
        var cnabLine = CreateCnabLine(2, "20250103", "1500000");

        // Act
        var result = _parser.Parse(cnabLine).First();

        // Assert
        result.Sign.Should().Be('-');
        result.TransactionTypeDescription.Should().Be("Boleto");
    }

    [Fact]
    public void Parse_ShouldExtractDateCorrectly()
    {
        // Arrange
        var cnabLine = CreateCnabLine(1, "20250115", "1500000");

        // Act
        var result = _parser.Parse(cnabLine).First();

        // Assert
        result.Date.Should().Be(new DateTime(2025, 1, 15));
    }

    [Fact]
    public void Parse_WithEmptyContent_ShouldReturnEmptyList()
    {
        // Arrange
        var cnabContent = "";

        // Act
        var result = _parser.Parse(cnabContent);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void Parse_WithAllValidTransactionTypes_ShouldParseAll()
    {
        // Arrange
        var lines = new List<string>();
        for (int i = 1; i <= 9; i++)
        {
            lines.Add(CreateCnabLine(i, "20250103", "1500000"));
        }
        var cnabContent = string.Join("\n", lines);

        // Act
        var result = _parser.Parse(cnabContent).ToList();

        // Assert
        result.Should().HaveCount(9);
        result.Select(r => r.Type).Should().ContainInOrder(1, 2, 3, 4, 5, 6, 7, 8, 9);
    }
}
