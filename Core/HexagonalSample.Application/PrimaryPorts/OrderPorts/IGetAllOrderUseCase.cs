using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.OrderPorts
{
    public interface IGetAllOrderUseCase
    {
        Task<List<Order>> ExecuteAsync();
    }
}
