using HexagonalSample.Application.DtoClasses.AppUsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.PrimaryPorts.AppUserPorts
{
    public interface ICreateAppUserUseCase
    {
        Task ExecuteAsync(CreateAppUserCommand command);
    }
}
