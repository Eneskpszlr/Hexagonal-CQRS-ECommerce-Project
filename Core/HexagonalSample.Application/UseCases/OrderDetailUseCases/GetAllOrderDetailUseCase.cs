using HexagonalSample.Application.PrimaryPorts.OrderDetailPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.OrderDetailUseCases
{
    public class GetAllOrderDetailUseCase : IGetAllOrderDetailUseCase
    {
        private readonly IOrderDetailRepository _repository;
        public GetAllOrderDetailUseCase(IOrderDetailRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<OrderDetail>> ExecuteAsync()
        {
            var orderDetails = await _repository.GetAllAsync();
            return orderDetails.Select(o => new OrderDetail
            {
                Id = o.Id,
                OrderId = o.OrderId,
                ProductId = o.ProductId,
                CreatedDate = o.CreatedDate,
                UpdatedDate = o.UpdatedDate
            }).ToList();
        }
    }
}
