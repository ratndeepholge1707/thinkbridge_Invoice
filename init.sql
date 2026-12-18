CREATE DATABASE IF NOT EXISTS invoice_db;
USE invoice_db;

CREATE TABLE IF NOT EXISTS Invoices (
    InvoiceID INT PRIMARY KEY,
    CustomerName VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS InvoiceItems (
    ItemID INT PRIMARY KEY,
    InvoiceID INT NOT NULL,
    Name VARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (InvoiceID) REFERENCES Invoices(InvoiceID)
);

INSERT INTO Invoices (InvoiceID, CustomerName)
VALUES (1, 'John Doe')
ON DUPLICATE KEY UPDATE CustomerName = VALUES(CustomerName);

INSERT INTO InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES
    (1, 1, 'Widget A', 19.99),
    (2, 1, 'Widget B', 42.50),
    (3, 1, 'Installation', 75.00)
ON DUPLICATE KEY UPDATE
    Name = VALUES(Name),
    Price = VALUES(Price);
