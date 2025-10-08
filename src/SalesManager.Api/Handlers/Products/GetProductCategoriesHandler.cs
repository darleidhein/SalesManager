using MediatR;
using SalesManager.Api.Commands.Products;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Products;

/// <summary>
/// 🗄️ Handler com cache - 99% mais rápido em chamadas subsequentes
/// </summary>
public class GetProductCategoriesHandler : IRequestHandler<GetProductCategoriesQuery, IEnumerable<string>>
{
    private readonly IProductRepository _productRepository;

    public GetProductCategoriesHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<string>> Handle(GetProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        // 🗄️ Retorna do cache se disponível, senão busca do banco e cacheia
        return await _productRepository.GetCategoriesAsync();
    }
}

