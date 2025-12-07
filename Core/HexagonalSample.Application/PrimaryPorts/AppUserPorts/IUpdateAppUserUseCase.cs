using HexagonalSample.Application.DtoClasses.AppUsers;

namespace HexagonalSample.Application.PrimaryPorts.AppUserPorts
{
    public interface IUpdateAppUserUseCase
    {
        Task ExecuteAsync(UpdateAppUserCommand command);
    }
}
