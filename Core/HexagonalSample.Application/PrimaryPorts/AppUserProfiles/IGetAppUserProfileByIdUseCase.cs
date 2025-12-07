using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.AppUserProfiles
{
    public interface IGetAppUserProfileByIdUseCase
    {
        Task<AppUserProfile> ExecuteAsync(int id);
    }
}
