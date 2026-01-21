using Genocs.DapperDemo.Domain.Models;
using Genocs.DapperDemo.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Genocs.Dapper.Demo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ILogger<InvoicesController> _logger;

    public InvoicesController(IInvoiceRepository invoiceRepository, ILogger<InvoicesController> logger)
    {
        _invoiceRepository = invoiceRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get all invoices
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetAllInvoices()
    {
        try
        {
            var invoices = await _invoiceRepository.GetAllInvoicesAsync();
            return Ok(invoices);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all invoices");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get invoice by id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Invoice>> GetInvoiceById(int id)
    {
        try
        {
            var invoice = await _invoiceRepository.GetInvoiceByIdAsync(id);
            if (invoice == null)
            {
                return NotFound();
            }
            return Ok(invoice);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving invoice with id {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get invoices by customer id
    /// </summary>
    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoicesByCustomerId(int customerId)
    {
        try
        {
            var invoices = await _invoiceRepository.GetInvoicesByCustomerIdAsync(customerId);
            return Ok(invoices);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving invoices for customer {CustomerId}", customerId);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get invoices by status
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoicesByStatus(string status)
    {
        try
        {
            var invoices = await _invoiceRepository.GetInvoicesByStatusAsync(status);
            return Ok(invoices);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving invoices with status {Status}", status);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create a new invoice
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Invoice>> CreateInvoice([FromBody] Invoice invoice)
    {
        try
        {
            if (invoice == null)
            {
                return BadRequest("Invoice cannot be null");
            }

            var id = await _invoiceRepository.CreateInvoiceAsync(invoice);
            invoice.Id = id;
            return CreatedAtAction(nameof(GetInvoiceById), new { id = id }, invoice);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating invoice");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update an existing invoice
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInvoice(int id, [FromBody] Invoice invoice)
    {
        try
        {
            if (invoice == null || invoice.Id != id)
            {
                return BadRequest("Invalid invoice data");
            }

            var result = await _invoiceRepository.UpdateInvoiceAsync(invoice);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating invoice with id {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Delete an invoice
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInvoice(int id)
    {
        try
        {
            var result = await _invoiceRepository.DeleteInvoiceAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting invoice with id {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get total revenue from paid invoices
    /// </summary>
    [HttpGet("revenue/total")]
    public async Task<ActionResult<decimal>> GetTotalRevenue()
    {
        try
        {
            var totalRevenue = await _invoiceRepository.GetTotalRevenueAsync();
            return Ok(new { totalRevenue });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating total revenue");
            return StatusCode(500, "Internal server error");
        }
    }
}
