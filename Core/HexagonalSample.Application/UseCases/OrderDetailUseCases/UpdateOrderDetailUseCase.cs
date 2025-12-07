using HexagonalSample.Application.DtoClasses.OrderDetails;
using HexagonalSample.Application.PrimaryPorts.OrderDetailPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.OrderDetailUseCases
{
    public class UpdateOrderDetailUseCase : IUpdateOrderDetailUseCase
    {
        private readonly IOrderDetailRepository _repository;
        public UpdateOrderDetailUseCase(IOrderDetailRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(UpdateOrderDetailCommand command)
        {
            var orderDetail = await _repository.GetByIdAsync(command.Id);
            if (orderDetail == null)
                throw new Exception("Sipariş detayı bulunamadı");
            orderDetail.OrderId = command.OrderId;
            orderDetail.ProductId = command.ProductId;
            orderDetail.UpdatedDate = DateTime.Now;
            await _repository.UpdateAsync(orderDetail);
        }
    }
}
