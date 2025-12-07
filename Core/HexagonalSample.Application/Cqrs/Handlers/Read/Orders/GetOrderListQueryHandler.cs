using HexagonalSample.Application.Cqrs.Queries.Orders;
using HexagonalSample.Application.Cqrs.Results.ReadResults.Orders;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.Orders
{
    public class GetOrderListQueryHandler : IRequestHandler<GetOrderQuery, List<GetOrderQueryResult>>
    {
        private readonly IOrderRepository _repository;

        public GetOrderListQueryHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetOrderQueryResult>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            var orders = await _repository.GetAllAsync();

            return orders.Select(o => new GetOrderQueryResult
            {
                Id = o.Id,
                ShippingAddress = o.ShippingAddress
            }).ToList();
        }
    }
}
