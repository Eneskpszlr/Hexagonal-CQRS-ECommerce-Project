using HexagonalSample.Application.DtoClasses.OrderDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.PrimaryPorts.OrderDetailPorts
{
    public interface ICreateOrderDetailUseCase
    {
        Task ExecuteAsync(CreateOrderDetailCommand command);
    }
}
