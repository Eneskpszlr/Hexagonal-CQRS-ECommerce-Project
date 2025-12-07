using HexagonalSample.Application.DtoClasses.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.PrimaryPorts.OrderPorts
{
    public interface ICreateOrderUseCase
    {
        Task ExecuteAsync(CreateOrderCommand command);
    }
}
