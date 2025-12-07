using HexagonalSample.Application.PrimaryPorts.OrderDetailPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.OrderDetailUseCases
{
    public class GetOrderDetailByIdUseCase : IGetOrderDetailByIdUseCase
    {
        private readonly IOrderDetailRepository _repository;
        public GetOrderDetailByIdUseCase(IOrderDetailRepository repository)
        {
            _repository = repository;
        }
        public async Task<OrderDetail> ExecuteAsync(int id)
        {
            var orderDetail = await _repository.GetByIdAsync(id);

            if (orderDetail == null)
                throw new Exception("Sipariş detayı bulunamadı.");

            return new OrderDetail
            {
                Id = orderDetail.Id,
                OrderId = orderDetail.OrderId,
                ProductId = orderDetail.ProductId,
                CreatedDate = orderDetail.CreatedDate,
                UpdatedDate = orderDetail.UpdatedDate
            };
        }
    }
}
