using HexagonalSample.Application.Cqrs.Commands.OrderDetails;
using HexagonalSample.Application.Cqrs.Results.WriteResults.OrderDetails;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.OrderDetails
{
    public class UpdateOrderDetailCommandHandler : IRequestHandler<UpdateOrderDetailCommand, UpdateOrderDetailCommandResult>
    {
        private readonly IOrderDetailRepository _repository;

        public UpdateOrderDetailCommandHandler(IOrderDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateOrderDetailCommandResult> Handle(UpdateOrderDetailCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new UpdateOrderDetailCommandResult
                {
                    Success = false,
                    Message = "OrderDetail bulunamadı."
                };
            }

            var updated = new OrderDetail
            {
                Id = existing.Id,
                OrderId = request.OrderId,
                ProductId = request.ProductId,
                CreatedDate = existing.CreatedDate,
                UpdatedDate = DateTime.Now
            };

            await _repository.UpdateAsync(updated);

            return new UpdateOrderDetailCommandResult
            {
                Success = true,
                Message = "Sipariş detayı başarıyla güncellendi.",
                EntityId = existing.Id
            };
        }
    }
}
