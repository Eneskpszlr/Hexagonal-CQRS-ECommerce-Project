using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using HexagonalSample.Persistence.EFData;

namespace HexagonalSample.Persistence.EFRepositories
{
    public class OrderDetailRepository(MyContext context) : BaseRepository<OrderDetail>(context), IOrderDetailRepository
    {
    }
}
