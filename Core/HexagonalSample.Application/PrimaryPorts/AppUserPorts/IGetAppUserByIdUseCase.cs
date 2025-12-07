using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.AppUserPorts
{
    public interface IGetAppUserByIdUseCase
    {
        Task<AppUser> ExecuteAsync(int id);
    }
}
