using HexagonalSample.Application.PrimaryPorts.CategoryPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.CategoryUseCases
{
    public class RemoveCategoryUseCase : IRemoveCategoryUseCase
    {
        private readonly ICategoryRepository _repository;

        public RemoveCategoryUseCase(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                throw new Exception("Kategori bulunamadı");

            await _repository.DeleteAsync(category);
        }
    }
}
