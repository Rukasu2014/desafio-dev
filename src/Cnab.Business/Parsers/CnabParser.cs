using Cnab.Business.Contracts.Dtos;

namespace Cnab.Business.Parsers;

public class CnabParser
{
    private static readonly Dictionary<int, (string Description, char Sign)> TransactionTypes = new()
    {
        { 1, ("Débito", '+') },
        { 2, ("Boleto", '-') },
        { 3, ("Financiamento", '-') },
        { 4, ("Crédito", '+') },
        { 5, ("Recebimento Empréstimo", '+') },
        { 6, ("Vendas", '+') },
        { 7, ("Recebimento TED", '+') },
        { 8, ("Recebimento DOC", '+') },
        { 9, ("Aluguel", '-') }
    };

    public IEnumerable<CnabTransactionDto> Parse(string fileContent)
    {
        var transactions = new List<CnabTransactionDto>();
        var lines = fileContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            if (line.Length < 81)
                continue;

            try
            {
                var transaction = ParseLine(line);
                if (transaction != null)
                    transactions.Add(transaction);
            }
            catch
            {
                // Skip invalid lines
                continue;
            }
        }

        return transactions;
    }

    private static CnabTransactionDto? ParseLine(string line)
    {
        // Extract fields according to CNAB documentation
        // Field positions are 1-based in the spec, but we use 0-based indexing
        var type = int.Parse(line.Substring(0, 1));
        var dateStr = line.Substring(1, 8);
        var amountStr = line.Substring(9, 10);
        var cpf = line.Substring(19, 11).Trim();
        var card = line.Substring(30, 12).Trim();
        var timeStr = line.Substring(42, 6);
        var ownerName = line.Length > 48 ? line.Substring(48, Math.Min(14, line.Length - 48)).Trim() : string.Empty;
        var storeName = line.Length > 62 ? line.Substring(62, Math.Min(19, line.Length - 62)).Trim() : string.Empty;

        if (!TransactionTypes.TryGetValue(type, out var transactionInfo))
            return null;

        // Parse date (YYYYMMDD format)
        try
        {
            var year = int.Parse(dateStr.Substring(0, 4));
            var month = int.Parse(dateStr.Substring(4, 2));
            var day = int.Parse(dateStr.Substring(6, 2));
            var date = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);

            // Parse time (HHmmss format)
            var hour = int.Parse(timeStr.Substring(0, 2));
            var minute = int.Parse(timeStr.Substring(2, 2));
            var second = int.Parse(timeStr.Substring(4, 2));
            var time = new TimeOnly(hour, minute, second);

            // Parse amount (divide by 100 to normalize)
            var amount = decimal.Parse(amountStr) / 100m;

            return new CnabTransactionDto
            {
                Type = type,
                Date = date,
                Amount = amount,
                Cpf = cpf,
                Card = card,
                Time = time,
                OwnerName = ownerName,
                StoreName = storeName,
                TransactionTypeDescription = transactionInfo.Description,
                Sign = transactionInfo.Sign
            };
        }
        catch
        {
            return null;
        }
    }
}
