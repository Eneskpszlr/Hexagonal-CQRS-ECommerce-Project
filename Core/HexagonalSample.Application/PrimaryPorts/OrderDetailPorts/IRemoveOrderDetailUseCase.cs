namespace HexagonalSample.Application.PrimaryPorts.OrderDetailPorts
{
    public interface IRemoveOrderDetailUseCase
    {
        Task ExecuteAsync(int id);
    }
}
