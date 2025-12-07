using HexagonalSample.Application.DtoClasses.Orders;
using HexagonalSample.Application.PrimaryPorts.OrderPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.UseCases.OrderUseCases
{
    public class CreateOrderUseCase : ICreateOrderUseCase
    {
        private readonly IOrderRepository _repository;

        public CreateOrderUseCase(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(CreateOrderCommand command)
        {
            Order order = new Order()
            {
                ShippingAddress = command.ShippingAddress,
                AppUserId = command.AppUserId,
                CreatedDate = DateTime.Now
            };
            await _repository.CreateAsync(order);
        }
    }
}
