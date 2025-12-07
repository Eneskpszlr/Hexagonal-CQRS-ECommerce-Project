using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.DtoClasses.Orders
{
    public class CreateOrderCommand
    {
        public string ShippingAddress { get; set; }
        public int? AppUserId { get; set; }
    }
}
