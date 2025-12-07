using HexagonalSample.Application.Cqrs.Results.ReadResults.Products;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Queries.Products
{
    public class GetProductByIdQuery : IRequest<GetProductByIdQueryResult>
    {
        public GetProductByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
