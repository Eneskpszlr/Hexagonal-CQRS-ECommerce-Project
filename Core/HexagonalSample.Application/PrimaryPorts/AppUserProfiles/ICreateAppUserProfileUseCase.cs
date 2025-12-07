using HexagonalSample.Application.DtoClasses.AppUserProfiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.PrimaryPorts.AppUserProfiles
{
    public interface ICreateAppUserProfileUseCase
    {
        Task ExecuteAsync(CreateAppUserProfileCommand command);
    }
}
