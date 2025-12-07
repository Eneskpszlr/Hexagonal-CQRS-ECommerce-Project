using HexagonalSample.Application.DtoClasses.AppUserProfiles;
using HexagonalSample.Application.PrimaryPorts.AppUserProfiles;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.AppUserProfileUseCases
{
    public class UpdateAppUserProfileUseCase : IUpdateAppUserProfileUseCase
    {
        private readonly IAppUserProfileRepository _repository;
        public UpdateAppUserProfileUseCase(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(UpdateAppUserProfileCommand command)
        {
            var appUserProfile = await _repository.GetByIdAsync(command.Id);
            if (appUserProfile == null)
                throw new Exception("Kullanıcı profili bulunamadı");
            appUserProfile.FirstName = command.FirstName;
            appUserProfile.LastName = command.LastName;
            appUserProfile.UpdatedDate = DateTime.Now;
            await _repository.UpdateAsync(appUserProfile);
        }
    }
}
