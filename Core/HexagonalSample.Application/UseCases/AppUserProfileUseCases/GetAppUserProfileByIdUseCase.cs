using HexagonalSample.Application.PrimaryPorts.AppUserProfiles;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.AppUserProfileUseCases
{
    public class GetAppUserProfileByIdUseCase : IGetAppUserProfileByIdUseCase
    {
        private readonly IAppUserProfileRepository _repository;
        public GetAppUserProfileByIdUseCase(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }
        public async Task<AppUserProfile> ExecuteAsync(int id)
        {
            var appUserProfile = await _repository.GetByIdAsync(id);
            if (appUserProfile == null)
                throw new Exception("Kullanıcı profili bulunamadı");
            return new AppUserProfile
            {
                Id = appUserProfile.Id,
                FirstName = appUserProfile.FirstName,
                LastName = appUserProfile.LastName,
                CreatedDate = appUserProfile.CreatedDate,
                UpdatedDate = appUserProfile.UpdatedDate
            };
        }
    }
}
