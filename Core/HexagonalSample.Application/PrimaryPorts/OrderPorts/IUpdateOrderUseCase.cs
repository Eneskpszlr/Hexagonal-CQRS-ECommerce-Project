using HexagonalSample.Application.DtoClasses.Orders;

namespace HexagonalSample.Application.PrimaryPorts.OrderPorts
{
    public interface IUpdateOrderUseCase
    {
        Task ExecuteAsync(UpdateOrderCommand command);
    }
}
