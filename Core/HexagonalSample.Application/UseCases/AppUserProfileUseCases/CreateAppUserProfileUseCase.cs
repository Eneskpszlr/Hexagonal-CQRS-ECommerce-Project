using HexagonalSample.Application.DtoClasses.AppUserProfiles;
using HexagonalSample.Application.PrimaryPorts.AppUserProfiles;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.UseCases.AppUserProfileUseCases
{
    public class CreateAppUserProfileUseCase : ICreateAppUserProfileUseCase
    {
        private readonly IAppUserProfileRepository _repository;

        public CreateAppUserProfileUseCase(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public Task ExecuteAsync(CreateAppUserProfileCommand command)
        {
            AppUserProfile appUserProfile = new AppUserProfile()
            {
                FirstName = command.FirstName,
                LastName = command.LastName,
                CreatedDate = DateTime.Now
            };
            return _repository.CreateAsync(appUserProfile);
        }
    }
}
