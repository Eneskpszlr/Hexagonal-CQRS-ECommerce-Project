using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.OrderDetailPorts
{
    public interface IGetOrderDetailByIdUseCase
    {
        Task<OrderDetail> ExecuteAsync(int id);
    }
}
