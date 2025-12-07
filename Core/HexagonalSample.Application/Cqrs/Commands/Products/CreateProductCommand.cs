using HexagonalSample.Application.Cqrs.Results.WriteResults.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Commands.Products
{
    public class CreateProductCommand : IRequest<CreateProductCommandResult>
    {
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int CategoryId { get; set; }
    }
}
