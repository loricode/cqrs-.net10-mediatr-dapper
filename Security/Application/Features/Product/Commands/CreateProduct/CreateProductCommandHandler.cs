using MediatR;
using System.Collections.Generic;
using Domain.Entities.Product;
using Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.Product.Commands.CreateProduct;
public class CreateProductCommandHandler
{
    public class Handler(IProductRepository ProductoRepository)
    : IRequestHandler<CreateProductCommand, Unit>
    {
        private readonly IProductRepository _ProductoRepository = ProductoRepository;

        public async Task<Unit> Handle(CreateProductCommand rq, CancellationToken cancellationToken)
        {
            await _ProductoRepository.CreateProduct(rq.NameProduct, rq.Price);
             return Unit.Value;
        }

    }

}
