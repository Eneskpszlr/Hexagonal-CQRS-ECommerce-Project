using HexagonalSample.Application.PrimaryPorts.AppUserPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.AppUserUseCases
{
    public class GetAppUserByIdUseCase : IGetAppUserByIdUseCase
    {
        private readonly IAppUserRepository _repository;
        public GetAppUserByIdUseCase(IAppUserRepository repository)
        {
            _repository = repository;
        }
        public async Task<AppUser> ExecuteAsync(int id)
        {
            var appUser = await _repository.GetByIdAsync(id);
            if (appUser == null)
                throw new Exception("Kullanıcı bulunamadı");
            return new AppUser
            {
                Id = appUser.Id,
                UserName = appUser.UserName,
                CreatedDate = appUser.CreatedDate,
                UpdatedDate = appUser.UpdatedDate
            };
        }
    }
}
