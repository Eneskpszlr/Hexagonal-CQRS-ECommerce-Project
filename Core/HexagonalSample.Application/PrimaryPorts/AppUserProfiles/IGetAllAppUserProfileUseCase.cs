using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.AppUserProfiles
{
    public interface IGetAllAppUserProfileUseCase
    {
        Task<List<AppUserProfile>> ExecuteAsync();
    }
}
