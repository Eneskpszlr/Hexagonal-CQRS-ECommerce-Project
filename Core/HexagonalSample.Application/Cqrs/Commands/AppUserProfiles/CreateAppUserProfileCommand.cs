using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUserProfiles;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Commands.AppUserProfiles
{
    public class CreateAppUserProfileCommand : IRequest<CreateAppUserProfileCommandResult>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
