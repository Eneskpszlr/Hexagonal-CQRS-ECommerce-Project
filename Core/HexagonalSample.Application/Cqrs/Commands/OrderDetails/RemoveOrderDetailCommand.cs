using HexagonalSample.Application.Cqrs.Results.WriteResults.OrderDetails;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.OrderDetails
{
    public class RemoveOrderDetailCommand : IRequest<RemoveOrderDetailCommandResult>
    {
        public RemoveOrderDetailCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
