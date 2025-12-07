using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.OrderPorts
{
    public interface IGetOrderByIdUseCase
    {
        Task<Order> ExecuteAsync(int id);
    }
}
