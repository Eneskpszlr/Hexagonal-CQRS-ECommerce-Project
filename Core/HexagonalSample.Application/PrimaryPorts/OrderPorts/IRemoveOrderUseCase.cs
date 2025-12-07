namespace HexagonalSample.Application.PrimaryPorts.OrderPorts
{
    public interface IRemoveOrderUseCase
    {
        Task ExecuteAsync(int id);
    }
}
