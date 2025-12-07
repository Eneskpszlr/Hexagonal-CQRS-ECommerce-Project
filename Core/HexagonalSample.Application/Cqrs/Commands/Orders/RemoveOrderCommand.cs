using HexagonalSample.Application.Cqrs.Results.WriteResults.Orders;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.Orders
{
    public class RemoveOrderCommand : IRequest<RemoveOrderCommandResult>
    {
        public RemoveOrderCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
