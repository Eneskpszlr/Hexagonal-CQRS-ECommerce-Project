namespace HexagonalSample.Application.PrimaryPorts.AppUserProfiles
{
    public interface IRemoveAppUserProfileUseCase
    {
        Task ExecuteAsync(int id);
    }
}
