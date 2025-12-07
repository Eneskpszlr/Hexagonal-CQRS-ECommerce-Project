namespace HexagonalSample.Application.PrimaryPorts.AppUserPorts
{
    public interface IRemoveAppUserUseCase
    {
        Task ExecuteAsync(int id);
    }
}
