using HexagonalSample.Application.DtoClasses.OrderDetails;
using HexagonalSample.Application.PrimaryPorts.OrderDetailPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.UseCases.OrderDetailUseCases
{
    public class CreateOrderDetailUseCase : ICreateOrderDetailUseCase
    {
        private readonly IOrderDetailRepository _repository;

        public CreateOrderDetailUseCase(IOrderDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(CreateOrderDetailCommand command)
        {
            OrderDetail orderDetail = new OrderDetail()
            {
                OrderId = command.OrderId,
                ProductId = command.ProductId,
                CreatedDate = DateTime.Now
            };
            await _repository.CreateAsync(orderDetail);
        }
    }
}
