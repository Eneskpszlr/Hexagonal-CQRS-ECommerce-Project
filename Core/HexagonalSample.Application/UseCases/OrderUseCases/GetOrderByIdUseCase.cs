using HexagonalSample.Application.PrimaryPorts.OrderPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.OrderUseCases
{
    public class GetOrderByIdUseCase : IGetOrderByIdUseCase
    {
        private readonly IOrderRepository _repository;
        public GetOrderByIdUseCase(IOrderRepository repository)
        {
            _repository = repository;
        }
        public async Task<Order> ExecuteAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);
            if (order == null)
                throw new Exception("Sipariş bulunamadı");
            return new Order
            {
                Id = order.Id,
                ShippingAddress = order.ShippingAddress,
                AppUserId = order.AppUserId,
                CreatedDate = order.CreatedDate,
                UpdatedDate = order.UpdatedDate
            };
        }
    }
}
