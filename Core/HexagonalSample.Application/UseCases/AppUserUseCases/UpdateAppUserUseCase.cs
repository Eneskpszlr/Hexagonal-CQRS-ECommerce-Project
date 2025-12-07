using HexagonalSample.Application.DtoClasses.AppUsers;
using HexagonalSample.Application.PrimaryPorts.AppUserPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.AppUserUseCases
{
    public class UpdateAppUserUseCase : IUpdateAppUserUseCase
    {
        private readonly IAppUserRepository _repository;
        public UpdateAppUserUseCase(IAppUserRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(UpdateAppUserCommand command)
        {
            var appUser = await _repository.GetByIdAsync(command.Id);
            if (appUser == null)
                throw new Exception("Kullanıcı bulunamadı");
            appUser.UserName = command.UserName;
            appUser.Password = command.Password;
            appUser.UpdatedDate = DateTime.Now;
            await _repository.UpdateAsync(appUser);
        }
    }
}
