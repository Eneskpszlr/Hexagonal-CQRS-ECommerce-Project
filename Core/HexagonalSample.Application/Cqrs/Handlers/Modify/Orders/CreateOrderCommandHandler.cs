using HexagonalSample.Application.Cqrs.Commands.Orders;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Orders;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Handlers.Orders
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderCommandResult>
    {
        private readonly IOrderRepository _repository;

        public CreateOrderCommandHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateOrderCommandResult> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var order = new Order
            {
                AppUserId = request.AppUserId,
                ShippingAddress = request.ShippingAddress,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(order);

            return new CreateOrderCommandResult
            {
                Success = true,
                Message = "Sipariş başarıyla oluşturuldu.",
                EntityId = order.Id
            };
        }
    }
}
