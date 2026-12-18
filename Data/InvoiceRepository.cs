using Dapper;
using InvoiceApp.Models;
using MySqlConnector;

namespace InvoiceApp.Data;

public sealed class InvoiceRepository
{
    private readonly string _connectionString;

    public InvoiceRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");
    }

    public async Task<InvoiceResponse?> GetInvoiceAsync()
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        var invoice = await connection.QuerySingleOrDefaultAsync<InvoiceResponse>(
            """
            SELECT InvoiceID AS InvoiceId, CustomerName
            FROM Invoices
            ORDER BY InvoiceID
            LIMIT 1
            """);

        if (invoice is null)
        {
            return null;
        }

        var items = await connection.QueryAsync<InvoiceItemResponse>(
            """
            SELECT Name, Price
            FROM InvoiceItems
            WHERE InvoiceID = @InvoiceId
            ORDER BY ItemID
            """,
            new { invoice.InvoiceId });

        invoice.Items = items.ToList();
        invoice.Total = invoice.Items.Sum(item => item.Price);
        return invoice;
    }
}
