namespace HexagonalSample.Application.PrimaryPorts.CategoryPorts
{
    public interface IRemoveCategoryUseCase
    {
        Task ExecuteAsync(int id);
    }
}
