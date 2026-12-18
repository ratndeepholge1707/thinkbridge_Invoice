using MySqlConnector;

namespace InvoiceApp.Data;

public static class DatabaseInitializer
{
    private static readonly string[] Statements =
    [
        """
        CREATE TABLE IF NOT EXISTS Invoices (
            InvoiceID INT PRIMARY KEY,
            CustomerName VARCHAR(100) NOT NULL
        )
        """,
        """
        CREATE TABLE IF NOT EXISTS InvoiceItems (
            ItemID INT PRIMARY KEY,
            InvoiceID INT NOT NULL,
            Name VARCHAR(100) NOT NULL,
            Price DECIMAL(10,2) NOT NULL,
            FOREIGN KEY (InvoiceID) REFERENCES Invoices(InvoiceID)
        )
        """,
        """
        INSERT INTO Invoices (InvoiceID, CustomerName)
        VALUES (1, 'John Doe')
        ON DUPLICATE KEY UPDATE CustomerName = VALUES(CustomerName)
        """,
        """
        INSERT INTO InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES
            (1, 1, 'Widget A', 19.99),
            (2, 1, 'Widget B', 42.50),
            (3, 1, 'Installation', 75.00)
        ON DUPLICATE KEY UPDATE
            Name = VALUES(Name),
            Price = VALUES(Price)
        """
    ];

    public static async Task InitializeAsync(string connectionString, CancellationToken cancellationToken = default)
    {
        var delays = new[] { 0, 1, 2, 3, 5, 8, 8, 8 };
        Exception? lastError = null;

        foreach (var seconds in delays)
        {
            if (seconds > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(seconds), cancellationToken);
            }

            try
            {
                await using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync(cancellationToken);
                foreach (var statement in Statements)
                {
                    await using var command = new MySqlCommand(statement, connection);
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }

                return;
            }
            catch (MySqlException ex)
            {
                lastError = ex;
            }
        }

        throw new InvalidOperationException("Could not initialize the invoice database.", lastError);
    }
}
