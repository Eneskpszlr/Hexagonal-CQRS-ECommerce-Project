using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUserProfiles;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.AppUserProfiles
{
    public class RemoveAppUserProfileCommand : IRequest<RemoveAppUserProfileCommandResult>
    {
        public RemoveAppUserProfileCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
