using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.CategoryPorts
{
    public interface IGetAllCategoriesUseCase
    {
        Task<List<Category>> ExecuteAsync();
    }
}
