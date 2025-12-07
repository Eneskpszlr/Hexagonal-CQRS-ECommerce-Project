using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.ProductPorts
{
    public interface IGetAllProductUseCase
    {
        Task<List<Product>> ExecuteAsync();
    }
}
