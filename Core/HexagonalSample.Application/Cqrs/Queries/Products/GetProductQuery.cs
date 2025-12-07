using HexagonalSample.Application.Cqrs.Results.ReadResults.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Queries.Products
{
    public class GetProductQuery : IRequest<List<GetProductQueryResult>>
    {
    }
}
