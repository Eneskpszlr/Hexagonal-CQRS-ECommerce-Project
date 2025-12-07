using HexagonalSample.Application.Cqrs.Queries.Categories;
using HexagonalSample.Application.Cqrs.Results.ReadResults.Categories;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.Categories
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, GetCategoryByIdQueryResult>
    {
        private readonly ICategoryRepository _repository;

        public GetCategoryByIdQueryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                return null;

            return new GetCategoryByIdQueryResult
            {
                Id = entity.Id,
                CategoryName = entity.CategoryName,
                Description = entity.Description
            };
        }
    }
}
