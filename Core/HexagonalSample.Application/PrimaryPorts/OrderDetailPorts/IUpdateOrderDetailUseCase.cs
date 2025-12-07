using HexagonalSample.Application.DtoClasses.OrderDetails;

namespace HexagonalSample.Application.PrimaryPorts.OrderDetailPorts
{
    public interface IUpdateOrderDetailUseCase
    {
        Task ExecuteAsync(UpdateOrderDetailCommand command);
    }
}
