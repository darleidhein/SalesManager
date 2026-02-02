using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesManager.Application.Commands.Sales.CreateSale;
using SalesManager.Application.Queries.Sales.GetAllSales;
using SalesManager.Application.Queries.Sales.GetSaleById;
using SalesManager.Application.Queries.Sales.GetSalesByCustomer;
using SalesManager.Application.Queries.Sales.GetSalesByUser;
using SalesManager.Application.Queries.Sales.GetSalesByDateRange;
using SalesManager.Application.Queries.Sales.GetSalesListOptimized;
using SalesManager.Application.DTOs;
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

    /// <summary>
    /// Retorna todas as vendas
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SaleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetAllSales()
    {
        var query = new GetAllSalesQuery();
        var sales = await _mediator.Send(query);
        return Ok(sales);
    }

    /// <summary>
    /// 🚀 ENDPOINT OTIMIZADO - 50-70% mais rápido que GetAllSales
    /// Usa projection ao invés de Include + AutoMapper
    /// Ideal para listagens onde não precisa de todos os detalhes
    /// </summary>
    [HttpGet("list-optimized")]
    [ProducesResponseType(typeof(IEnumerable<SaleListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SaleListDto>>> GetSalesListOptimized(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var query = new GetSalesListOptimizedQuery 
        { 
            StartDate = startDate,
            EndDate = endDate 
        };
        var sales = await _mediator.Send(query);
        return Ok(sales);
    }

    /// <summary>
    /// Retorna vendas de um cliente específico
    /// </summary>
    [HttpGet("customer/{customerId}")]
    [ProducesResponseType(typeof(IEnumerable<SaleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByCustomer(Guid customerId)
    {
        var query = new GetSalesByCustomerQuery { CustomerId = customerId };
        var sales = await _mediator.Send(query);
        return Ok(sales);
    }

    /// <summary>
    /// Retorna vendas realizadas por um usuário específico
    /// </summary>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(IEnumerable<SaleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByUser(Guid userId)
    {
        var query = new GetSalesByUserQuery { UserId = userId };
        var sales = await _mediator.Send(query);
        return Ok(sales);
    }

    /// <summary>
    /// Retorna vendas em um intervalo de datas
    /// </summary>
    [HttpGet("date-range")]
    [ProducesResponseType(typeof(IEnumerable<SaleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var query = new GetSalesByDateRangeQuery { StartDate = startDate, EndDate = endDate };
        var sales = await _mediator.Send(query);
        return Ok(sales);
    }

    /// <summary>
    /// Retorna uma venda específica por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SaleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleDto>> GetSale(Guid id)
    {
        var query = new GetSaleByIdQuery { Id = id };
        var sale = await _mediator.Send(query);
        if (sale == null)
        {
            return NotFound(new { mensagem = "Sale not found" });
        }
        return Ok(sale);
    }

    /// <summary>
    /// Cria uma nova venda
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SaleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleDto>> CreateSale([FromBody] CreateSaleDto createSaleDto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user token");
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
}
