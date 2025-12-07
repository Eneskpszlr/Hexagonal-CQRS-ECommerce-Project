using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using HexagonalSample.Persistence.EFData;

namespace HexagonalSample.Persistence.EFRepositories
{
    public class OrderRepository(MyContext context) : BaseRepository<Order>(context), IOrderRepository
    {
    }
}
