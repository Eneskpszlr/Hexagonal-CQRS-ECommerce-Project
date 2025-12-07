using HexagonalSample.Application.PrimaryPorts.AppUserPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.AppUserUseCases
{
    public class GetAllAppUserUseCase : IGetAllAppUserUseCase
    {
        private readonly IAppUserRepository _repository;
        public GetAllAppUserUseCase(IAppUserRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<AppUser>> ExecuteAsync()
        {
            var appUsers = await _repository.GetAllAsync();
            return appUsers.Select(au => new AppUser
            {
                Id = au.Id,
                UserName = au.UserName,
                CreatedDate = au.CreatedDate,
                UpdatedDate = au.UpdatedDate
            }).ToList();
        }
    }
}
