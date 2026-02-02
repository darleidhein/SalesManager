using MediatR;

namespace SalesManager.Application.Queries.Products.GetProductCategories;

public class GetProductCategoriesQuery : IRequest<IEnumerable<string>>
{
}
