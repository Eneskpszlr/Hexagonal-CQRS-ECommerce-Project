using HexagonalSample.Application.DtoClasses.Orders;
using HexagonalSample.Application.PrimaryPorts.OrderPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.OrderUseCases
{
    public class UpdateOrderUseCase : IUpdateOrderUseCase
    {
        private readonly IOrderRepository _repository;
        public UpdateOrderUseCase(IOrderRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(UpdateOrderCommand command)
        {
            var order = await _repository.GetByIdAsync(command.Id);
            if (order == null)
                throw new Exception("Sipariş bulunamadı");
            order.ShippingAddress = command.ShippingAddress;
            order.AppUserId = command.AppUserId;
            order.UpdatedDate = DateTime.Now;
            await _repository.UpdateAsync(order);
        }
    }
}
