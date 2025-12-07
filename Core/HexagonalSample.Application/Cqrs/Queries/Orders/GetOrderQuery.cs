using HexagonalSample.Application.Cqrs.Results.ReadResults.Orders;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Queries.Orders
{
    public class GetOrderQuery : IRequest<List<GetOrderQueryResult>>
    {
    }
}
