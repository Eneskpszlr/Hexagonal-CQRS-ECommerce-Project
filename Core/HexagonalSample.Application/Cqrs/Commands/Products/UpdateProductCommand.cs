using HexagonalSample.Application.Cqrs.Results.WriteResults.Products;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.Products
{
    public class UpdateProductCommand : IRequest<UpdateProductCommandResult>
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int CategoryId { get; set; }
    }
}
