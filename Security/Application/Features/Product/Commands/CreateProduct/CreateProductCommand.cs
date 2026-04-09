using MediatR;

namespace Application.Features.Product.Commands.CreateProduct;

public class CreateProductCommand : IRequest<Unit>
{
    public string NameProduct { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
