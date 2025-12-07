using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.CategoryPorts
{
    public interface IGetCategoryByIdUseCase
    {
        Task<Category> ExecuteAsync(int id);
    }
}
