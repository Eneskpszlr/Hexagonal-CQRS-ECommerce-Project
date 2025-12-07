using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.DtoClasses.OrderDetails
{
    public class CreateOrderDetailCommand
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
    }
}
