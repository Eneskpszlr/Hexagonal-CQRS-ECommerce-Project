using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUsers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Commands.AppUsers
{
    public class CreateAppUserCommand : IRequest<CreateAppUserCommandResult>
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
