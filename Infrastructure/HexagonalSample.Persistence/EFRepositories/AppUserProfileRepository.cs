using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using HexagonalSample.Persistence.EFData;

namespace HexagonalSample.Persistence.EFRepositories
{
    public class AppUserProfileRepository(MyContext context) : BaseRepository<AppUserProfile>(context), IAppUserProfileRepository
    {
    }
}
