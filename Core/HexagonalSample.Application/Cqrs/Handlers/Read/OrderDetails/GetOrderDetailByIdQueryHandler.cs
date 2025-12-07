using HexagonalSample.Application.Cqrs.Queries.OrderDetails;
using HexagonalSample.Application.Cqrs.Results.ReadResults.OrderDetails;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.OrderDetails
{
    public class GetOrderDetailByIdQueryHandler : IRequestHandler<GetOrderDetailByIdQuery, GetOrderDetailByIdQueryResult>
    {
        private readonly IOrderDetailRepository _repository;

        public GetOrderDetailByIdQueryHandler(IOrderDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetOrderDetailByIdQueryResult> Handle(GetOrderDetailByIdQuery request, CancellationToken cancellationToken)
        {
            var detail = await _repository.GetByIdAsync(request.Id);

            if (detail == null)
                return null;

            return new GetOrderDetailByIdQueryResult
            {
                Id = detail.Id,
                OrderId = detail.OrderId,
                ProductId = detail.ProductId
            };
        }
    }
}
