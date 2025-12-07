using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.ProductPorts
{
    public interface IGetProductByIdUseCase
    {
        Task<Product> ExecuteAsync(int id);
    }
}
