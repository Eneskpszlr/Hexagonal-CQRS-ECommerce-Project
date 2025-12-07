using HexagonalSample.Application.Cqrs.Commands.OrderDetails;
using HexagonalSample.Application.Cqrs.Results.WriteResults.OrderDetails;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.OrderDetails
{
    public class RemoveOrderDetailCommandHandler : IRequestHandler<RemoveOrderDetailCommand, RemoveOrderDetailCommandResult>
    {
        private readonly IOrderDetailRepository _repository;

        public RemoveOrderDetailCommandHandler(IOrderDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveOrderDetailCommandResult> Handle(RemoveOrderDetailCommand request, CancellationToken cancellationToken)
        {
            var detail = await _repository.GetByIdAsync(request.Id);

            if (detail == null)
            {
                return new RemoveOrderDetailCommandResult
                {
                    Success = false,
                    Message = "OrderDetail bulunamadı."
                };
            }

            await _repository.DeleteAsync(detail);

            return new RemoveOrderDetailCommandResult
            {
                Success = true,
                Message = "Sipariş detayı başarıyla silindi.",
                EntityId = detail.Id
            };
        }
    }
}
