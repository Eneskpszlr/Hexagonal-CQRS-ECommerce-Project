using HexagonalSample.Application.DtoClasses.Categories;
using HexagonalSample.Application.PrimaryPorts.CategoryPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.CategoryUseCases
{
    public class UpdateCategoryUseCase : IUpdateCategoryUseCase
    {
        private readonly ICategoryRepository _repository;

        public UpdateCategoryUseCase(ICategoryRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(UpdateCategoryCommand command)
        {
            var category = await _repository.GetByIdAsync(command.Id);

            if (category == null)
                throw new Exception("Kategori bulunamadı");

            category.CategoryName = command.CategoryName;
            category.Description = command.Description;
            category.UpdatedDate = DateTime.Now;

            await _repository.UpdateAsync(category);
        }
    }
}
