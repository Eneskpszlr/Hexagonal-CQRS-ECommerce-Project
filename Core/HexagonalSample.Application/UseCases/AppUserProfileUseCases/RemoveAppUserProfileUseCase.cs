using HexagonalSample.Application.PrimaryPorts.AppUserProfiles;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.AppUserProfileUseCases
{
    public class RemoveAppUserProfileUseCase : IRemoveAppUserProfileUseCase
    {
        private readonly IAppUserProfileRepository _repository;
        public RemoveAppUserProfileUseCase(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(int id)
        {
            var appUserProfile = await _repository.GetByIdAsync(id);
            if (appUserProfile == null)
                throw new Exception("Kullanıcı profili bulunamadı");
            await _repository.DeleteAsync(appUserProfile);
        }
    }
}
