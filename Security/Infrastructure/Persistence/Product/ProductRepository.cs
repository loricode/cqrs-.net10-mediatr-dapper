using Dapper;
using System.Data;
using Domain.Entities.Product;
using Application.Interfaces;

using Infrastructure.Persistence.Connections;


namespace Infrastructure.Persistence.Product;

public class ProductRepository(IConnectionDB connectionDB) : IProductRepository
{
    private readonly IConnectionDB _connectionDB = connectionDB;
    public async Task CreateProduct(string nameProduct, decimal price)
    {
        using var connection = _connectionDB.GetConnection();

        var parameters = new DynamicParameters();
        parameters.Add("@NameProduct", nameProduct);
        parameters.Add("@Price", price);

        await connection.ExecuteAsync(
            "sp_CreateProduct",
            parameters,
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<IEnumerable<ProductEntity>> GetAllProducts()
    {
        using var connection = _connectionDB.GetConnection();
        return await connection.QueryAsync<ProductEntity>(
            "sp_GetProducts",
            commandType: CommandType.StoredProcedure
        );
    }

}