using HexagonalSample.Application.Cqrs.Results.WriteResults.Orders;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.Orders
{
    public class UpdateOrderCommand : IRequest<UpdateOrderCommandResult>
    {
        public int Id { get; set; }
        public string ShippingAddress { get; set; }
        public int AppUserId { get; set; }
    }
}
