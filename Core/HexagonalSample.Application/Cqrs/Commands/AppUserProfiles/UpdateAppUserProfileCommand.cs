using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUserProfiles;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.AppUserProfiles
{
    public class UpdateAppUserProfileCommand : IRequest<UpdateAppUserProfileCommandResult>
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
