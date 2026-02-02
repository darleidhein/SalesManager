using MediatR;
using SalesManager.Application.Common;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Products.GetProductsPaged;

public class GetProductsPagedQuery : IRequest<PagedResult<ProductDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
