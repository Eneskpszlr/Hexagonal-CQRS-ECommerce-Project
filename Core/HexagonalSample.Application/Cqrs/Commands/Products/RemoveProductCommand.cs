using HexagonalSample.Application.Cqrs.Results.WriteResults.Products;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.Products
{
    public class RemoveProductCommand : IRequest<RemoveProductCommandResult>
    {
        public RemoveProductCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
