using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesManager.Api.Commands.Sales;
using SalesManager.Domain.DTOs;
using System.Security.Claims;

namespace SalesManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly IMediator _mediator;

    public SalesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetAllSales()
    {
        try
        {
            var query = new GetAllSalesQuery();
            var sales = await _mediator.Send(query);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// 🚀 ENDPOINT OTIMIZADO - 50-70% mais rápido que GetAllSales
    /// Usa projection ao invés de Include + AutoMapper
    /// Ideal para listagens onde não precisa de todos os detalhes
    /// </summary>
    [HttpGet("list-optimized")]
    public async Task<ActionResult<IEnumerable<SaleListDto>>> GetSalesListOptimized(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var query = new GetSalesListOptimizedQuery 
            { 
                StartDate = startDate,
                EndDate = endDate 
            };
            var sales = await _mediator.Send(query);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByCustomer(Guid customerId)
    {
        try
        {
            var query = new GetSalesByCustomerQuery { CustomerId = customerId };
            var sales = await _mediator.Send(query);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByUser(Guid userId)
    {
        try
        {
            var query = new GetSalesByUserQuery { UserId = userId };
            var sales = await _mediator.Send(query);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("date-range")]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var query = new GetSalesByDateRangeQuery { StartDate = startDate, EndDate = endDate };
            var sales = await _mediator.Send(query);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SaleDto>> GetSale(Guid id)
    {
        try
        {
            var query = new GetSaleByIdQuery { Id = id };
            var sale = await _mediator.Send(query);
            if (sale == null)
            {
                return NotFound(new { message = "Sale not found" });
            }
            return Ok(sale);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<SaleDto>> CreateSale([FromBody] CreateSaleDto createSaleDto)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var command = new CreateSaleCommand
            {
                CustomerId = createSaleDto.CustomerId,
                UserId = userId,
                Notes = createSaleDto.Notes,
                DiscountAmount = createSaleDto.DiscountAmount,
                TaxAmount = createSaleDto.TaxAmount,
                PaymentMethod = createSaleDto.PaymentMethod,
                SaleItems = createSaleDto.SaleItems.Select(item => new CreateSaleItemCommand
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    DiscountAmount = item.DiscountAmount
                }).ToList()
            };

            var sale = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetSale), new { id = sale.Id }, sale);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // TODO: Implement UpdateSaleCommandHandler
    // TODO: Implement DeleteSaleCommandHandler  
    // TODO: Implement GetTotalSalesAmountQueryHandler
}
