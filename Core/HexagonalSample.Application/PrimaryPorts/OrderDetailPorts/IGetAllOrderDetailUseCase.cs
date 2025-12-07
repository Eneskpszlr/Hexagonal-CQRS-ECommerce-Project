using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.OrderDetailPorts
{
    public interface IGetAllOrderDetailUseCase
    {
        Task<List<OrderDetail>> ExecuteAsync();
    }
}
