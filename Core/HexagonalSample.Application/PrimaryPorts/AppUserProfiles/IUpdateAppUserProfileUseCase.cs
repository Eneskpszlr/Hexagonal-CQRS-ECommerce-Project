using HexagonalSample.Application.DtoClasses.AppUserProfiles;

namespace HexagonalSample.Application.PrimaryPorts.AppUserProfiles
{
    public interface IUpdateAppUserProfileUseCase
    {
        Task ExecuteAsync(UpdateAppUserProfileCommand command);
    }
}
