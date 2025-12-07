using HexagonalSample.Application.PrimaryPorts.OrderDetailPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.OrderDetailUseCases
{
    public class RemoveOrderDetailUseCase : IRemoveOrderDetailUseCase
    {
        private readonly IOrderDetailRepository _repository;
        public RemoveOrderDetailUseCase(IOrderDetailRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(int id)
        {
            var orderDetail = await _repository.GetByIdAsync(id);
            if (orderDetail == null)
                throw new Exception("Sipariş detayı bulunamadı");
            await _repository.DeleteAsync(orderDetail);
        }
    }
}
