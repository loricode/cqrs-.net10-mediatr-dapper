namespace Domain.Entities.Product;

public class ProductEntity
{
    public Guid Id { get; set; }
    public string NameProduct { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}