using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUsers;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.AppUsers
{
    public class UpdateAppUserCommand : IRequest<UpdateAppUserCommandResult>
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
