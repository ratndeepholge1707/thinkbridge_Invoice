using InvoiceApp.Data;
using InvoiceApp.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace InvoiceApp.Controllers;

[ApiController]
[Route("api/invoice")]
[Produces("application/json")]
public class InvoiceController : ControllerBase
{
    private readonly InvoiceRepository _repository;

    public InvoiceController(InvoiceRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Returns the invoice, including the customer, line items, and total.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(InvoiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetInvoice()
    {
        try
        {
            var invoice = await _repository.GetInvoiceAsync();
            if (invoice is null)
            {
                return NotFound("No invoice found");
            }

            return Ok(invoice);
        }
        catch (MySqlException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "Invoice database is unavailable.");
        }
    }
}
