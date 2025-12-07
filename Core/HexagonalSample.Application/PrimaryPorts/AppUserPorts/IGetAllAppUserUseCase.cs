using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Application.PrimaryPorts.AppUserPorts
{
    public interface IGetAllAppUserUseCase
    {
        Task<List<AppUser>> ExecuteAsync();
    }
}
