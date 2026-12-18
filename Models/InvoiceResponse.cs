namespace InvoiceApp.Models;

public sealed class InvoiceResponse
{
    public int InvoiceId { get; set; }
    public string CustomerName { get; set; } = "";
    public List<InvoiceItemResponse> Items { get; set; } = [];
    public decimal Total { get; set; }
}

public sealed class InvoiceItemResponse
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}
