using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUsers;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.AppUsers
{
    public class RemoveAppUserCommand : IRequest<RemoveAppUserCommandResult>
    {
        public RemoveAppUserCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
