using MediatR;
using Domain.Entities.Product;
namespace Aplicacion.Features.Product.Querys;
public class GetAllProductQuery : IRequest<IEnumerable<ProductEntity>>
{
}