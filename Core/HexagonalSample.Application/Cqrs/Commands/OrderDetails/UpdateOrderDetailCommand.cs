using HexagonalSample.Application.Cqrs.Results.WriteResults.OrderDetails;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.OrderDetails
{
    public class UpdateOrderDetailCommand : IRequest<UpdateOrderDetailCommandResult>
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
    }
}
