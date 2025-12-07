using HexagonalSample.Application.Cqrs.Results.ReadResults.OrderDetails;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Queries.OrderDetails
{
    public class GetOrderDetailByIdQuery : IRequest<GetOrderDetailByIdQueryResult>
    {
        public GetOrderDetailByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
