using FluentValidation;

namespace Application.Features.Product.Commands.CreateProduct;
public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.NameProduct)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MinimumLength(3);

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0");
    }
}