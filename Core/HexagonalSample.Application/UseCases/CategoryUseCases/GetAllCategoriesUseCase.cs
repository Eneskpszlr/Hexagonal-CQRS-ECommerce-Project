using HexagonalSample.Application.PrimaryPorts.CategoryPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.CategoryUseCases
{
    public class GetAllCategoriesUseCase : IGetAllCategoriesUseCase
    {
        private readonly ICategoryRepository _repository;
        public GetAllCategoriesUseCase(ICategoryRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<Category>> ExecuteAsync()
        {
            var categories = await _repository.GetAllAsync();
            return categories.Select(c => new Category
            {
                Id = c.Id,
                CategoryName = c.CategoryName,
                Description = c.Description,
                CreatedDate = c.CreatedDate,
                UpdatedDate = c.UpdatedDate
            }).ToList();
        }
    }
}
