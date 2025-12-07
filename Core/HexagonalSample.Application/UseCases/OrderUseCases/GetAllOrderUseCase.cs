using HexagonalSample.Application.PrimaryPorts.OrderPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.OrderUseCases
{
    public class GetAllOrderUseCase : IGetAllOrderUseCase
    {
        private readonly IOrderRepository _repository;
        public GetAllOrderUseCase(IOrderRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<Order>> ExecuteAsync()
        {
            var orders = await _repository.GetAllAsync();
            return orders.Select(o => new Order
            {
                Id = o.Id,
                ShippingAddress = o.ShippingAddress,
                AppUserId = o.AppUserId,
                CreatedDate = o.CreatedDate,
                UpdatedDate = o.UpdatedDate
            }).ToList();
        }
    }
}
