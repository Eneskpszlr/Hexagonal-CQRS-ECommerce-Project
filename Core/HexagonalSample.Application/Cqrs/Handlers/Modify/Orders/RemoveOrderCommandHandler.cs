using HexagonalSample.Application.Cqrs.Commands.Orders;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Orders;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Orders
{
    public class RemoveOrderCommandHandler : IRequestHandler<RemoveOrderCommand, RemoveOrderCommandResult>
    {
        private readonly IOrderRepository _repository;

        public RemoveOrderCommandHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveOrderCommandResult> Handle(RemoveOrderCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new RemoveOrderCommandResult
                {
                    Success = false,
                    Message = "Sipariş bulunamadı."
                };
            }

            await _repository.DeleteAsync(existing);

            return new RemoveOrderCommandResult
            {
                Success = true,
                Message = "Sipariş başarıyla silindi.",
                EntityId = existing.Id
            };
        }
    }
}
