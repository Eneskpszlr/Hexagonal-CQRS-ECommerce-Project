using HexagonalSample.Application.Cqrs.Results.WriteResults.OrderDetails;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Commands.OrderDetails
{
    public class CreateOrderDetailCommand : IRequest<CreateOrderDetailCommandResult>
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
    }
}
