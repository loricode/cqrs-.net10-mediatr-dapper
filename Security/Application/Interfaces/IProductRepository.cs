using Domain.Entities.Product;

namespace Application.Interfaces;

public interface IProductRepository
{
    Task CreateProduct(string nameProduct, decimal price);
    Task<IEnumerable<ProductEntity>> GetAllProducts();

}
