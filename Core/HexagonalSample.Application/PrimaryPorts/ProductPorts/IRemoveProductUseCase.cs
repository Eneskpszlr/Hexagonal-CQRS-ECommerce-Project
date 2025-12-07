namespace HexagonalSample.Application.PrimaryPorts.ProductPorts
{
    public interface IRemoveProductUseCase
    {
        Task ExecuteAsync(int id);
    }
}
