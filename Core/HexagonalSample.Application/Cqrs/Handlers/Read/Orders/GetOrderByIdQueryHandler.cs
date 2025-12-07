using HexagonalSample.Application.Cqrs.Queries.Orders;
using HexagonalSample.Application.Cqrs.Results.ReadResults.Orders;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.Orders
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, GetOrderByIdQueryResult>
    {
        private readonly IOrderRepository _repository;

        public GetOrderByIdQueryHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetOrderByIdQueryResult> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _repository.GetByIdAsync(request.Id);

            if (order == null)
                return null;

            return new GetOrderByIdQueryResult
            {
                Id = order.Id,
                ShippingAddress = order.ShippingAddress,
            };
        }
    }
}
