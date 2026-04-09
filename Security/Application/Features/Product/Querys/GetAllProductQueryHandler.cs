using MediatR;
using Application.Interfaces;
using Domain.Entities.Product;

namespace Aplicacion.Features.Product.Querys;
public class GetAllProductQueryHandler(IProductRepository repo) : IRequestHandler<GetAllProductQuery, IEnumerable<ProductEntity>>
{
    public Task<IEnumerable<ProductEntity>> Handle(
        GetAllProductQuery request,
        CancellationToken cancellationToken)
    {
        return repo.GetAllProducts();
    }
}