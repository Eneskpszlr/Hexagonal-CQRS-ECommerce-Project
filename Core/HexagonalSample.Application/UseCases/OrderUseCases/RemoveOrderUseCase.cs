using HexagonalSample.Application.PrimaryPorts.OrderPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.OrderUseCases
{
    public class RemoveOrderUseCase : IRemoveOrderUseCase
    {
        private readonly IOrderRepository _repository;
        public RemoveOrderUseCase(IOrderRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);
            if (order == null)
                throw new Exception("Sipariş bulunamadı");
            await _repository.DeleteAsync(order);
        }
    }
}
