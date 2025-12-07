using HexagonalSample.Application.Cqrs.Commands.AppUserProfiles;
using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUserProfiles;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.AppUserProfiles
{
    public class CreateAppUserProfileCommandHandler : IRequestHandler<CreateAppUserProfileCommand, CreateAppUserProfileCommandResult>
    {
        private readonly IAppUserProfileRepository _repository;

        public CreateAppUserProfileCommandHandler(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateAppUserProfileCommandResult> Handle(CreateAppUserProfileCommand request, CancellationToken cancellationToken)
        {
            var profile = new AppUserProfile
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(profile);

            return new CreateAppUserProfileCommandResult
            {
                Success = true,
                Message = "Profil başarıyla oluşturuldu.",
                EntityId = profile.Id
            };
        }
    }
}
