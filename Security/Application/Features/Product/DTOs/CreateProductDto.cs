namespace Application.Features.Product.DTOs;

public class CreateProductDto
{
    public string NameProduct { get; set; } = string.Empty;
    public decimal Price { get; set; }
}