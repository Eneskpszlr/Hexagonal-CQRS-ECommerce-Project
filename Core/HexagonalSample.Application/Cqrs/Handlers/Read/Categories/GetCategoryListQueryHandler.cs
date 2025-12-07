using HexagonalSample.Application.Cqrs.Queries.Categories;
using HexagonalSample.Application.Cqrs.Results.ReadResults.Categories;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.Categories
{
    public class GetCategoryListQueryHandler : IRequestHandler<GetCategoryQuery, List<GetCategoryQueryResult>>
    {
        private readonly ICategoryRepository _repository;

        public GetCategoryListQueryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetCategoryQueryResult>> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.GetAllAsync();

            return list.Select(x => new GetCategoryQueryResult
            {
                Id = x.Id,
                CategoryName = x.CategoryName,
                Description = x.Description
            }).ToList();
        }
    }
}
