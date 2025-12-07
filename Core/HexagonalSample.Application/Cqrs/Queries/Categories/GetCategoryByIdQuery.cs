using HexagonalSample.Application.Cqrs.Results.ReadResults.Categories;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Queries.Categories
{
    public class GetCategoryByIdQuery : IRequest<GetCategoryByIdQueryResult>
    {
        public GetCategoryByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
