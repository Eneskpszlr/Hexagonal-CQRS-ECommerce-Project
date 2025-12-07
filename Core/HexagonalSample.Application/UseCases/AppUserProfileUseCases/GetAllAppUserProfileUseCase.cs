using HexagonalSample.Application.PrimaryPorts.AppUserProfiles;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.AppUserProfileUseCases
{
    public class GetAllAppUserProfileUseCase : IGetAllAppUserProfileUseCase
    {
        private readonly IAppUserProfileRepository _repository;
        public GetAllAppUserProfileUseCase(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AppUserProfile>> ExecuteAsync()
        {
            var appUserProfiles = await _repository.GetAllAsync();
            return appUserProfiles.Select(aup => new AppUserProfile
            {
                Id = aup.Id,
                FirstName = aup.FirstName,
                LastName = aup.LastName,
                CreatedDate = aup.CreatedDate,
                UpdatedDate = aup.UpdatedDate
            }).ToList();
        }
    }
}
