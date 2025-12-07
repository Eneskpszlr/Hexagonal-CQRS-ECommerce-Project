using HexagonalSample.Application.Cqrs.Results.ReadResults.Orders;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Queries.Orders
{
    public class GetOrderByIdQuery : IRequest<GetOrderByIdQueryResult>
    {
        public GetOrderByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
