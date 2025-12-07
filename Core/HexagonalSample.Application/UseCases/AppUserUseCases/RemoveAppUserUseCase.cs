using HexagonalSample.Application.PrimaryPorts.AppUserPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.AppUserUseCases
{
    public class RemoveAppUserUseCase : IRemoveAppUserUseCase
    {
        private readonly IAppUserRepository _repository;
        public RemoveAppUserUseCase(IAppUserRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(int id)
        {
            var appUser = await _repository.GetByIdAsync(id);
            if (appUser == null)
                throw new Exception("Kullanıcı bulunamadı");
            await _repository.DeleteAsync(appUser);
        }
    }
}
