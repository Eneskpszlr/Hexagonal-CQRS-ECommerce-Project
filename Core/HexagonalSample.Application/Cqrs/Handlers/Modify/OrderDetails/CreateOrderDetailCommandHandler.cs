using HexagonalSample.Application.Cqrs.Commands.OrderDetails;
using HexagonalSample.Application.Cqrs.Results.WriteResults.OrderDetails;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.OrderDetails
{
    public class CreateOrderDetailCommandHandler : IRequestHandler<CreateOrderDetailCommand, CreateOrderDetailCommandResult>
    {
        private readonly IOrderDetailRepository _repository;

        public CreateOrderDetailCommandHandler(IOrderDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateOrderDetailCommandResult> Handle(CreateOrderDetailCommand request, CancellationToken cancellationToken)
        {
            var detail = new OrderDetail
            {
                OrderId = request.OrderId,
                ProductId = request.ProductId,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(detail);

            return new CreateOrderDetailCommandResult
            {
                Success = true,
                Message = "Sipariş detayı başarıyla oluşturuldu.",
                EntityId = detail.Id
            };
        }
    }
}
