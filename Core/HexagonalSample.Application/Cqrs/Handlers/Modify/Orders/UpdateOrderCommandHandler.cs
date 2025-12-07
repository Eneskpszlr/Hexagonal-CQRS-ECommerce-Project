using HexagonalSample.Application.Cqrs.Commands.Orders;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Orders;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Orders
{
    public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, UpdateOrderCommandResult>
    {
        private readonly IOrderRepository _repository;

        public UpdateOrderCommandHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateOrderCommandResult> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new UpdateOrderCommandResult
                {
                    Success = false,
                    Message = "Sipariş bulunamadı."
                };
            }

            var updated = new Order
            {
                Id = existing.Id,
                AppUserId = request.AppUserId,
                ShippingAddress = request.ShippingAddress,
                CreatedDate = existing.CreatedDate,
                UpdatedDate = DateTime.Now
            };

            await _repository.UpdateAsync(updated);

            return new UpdateOrderCommandResult
            {
                Success = true,
                Message = "Sipariş başarıyla güncellendi.",
                EntityId = updated.Id
            };
        }
    }
}
