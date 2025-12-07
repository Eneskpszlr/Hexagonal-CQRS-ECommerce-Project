using HexagonalSample.Application.Cqrs.Results.WriteResults.Orders;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Commands.Orders
{
    public class CreateOrderCommand : IRequest<CreateOrderCommandResult>
    {
        public string ShippingAddress { get; set; }
        public int AppUserId { get; set; }
    }
}
