using HexagonalSample.Application.DtoClasses.AppUsers;
using HexagonalSample.Application.PrimaryPorts.AppUserPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.UseCases.AppUserUseCases
{
    public class CreateAppUserUseCase : ICreateAppUserUseCase
    {
        private readonly IAppUserRepository _repository;

        public CreateAppUserUseCase(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(CreateAppUserCommand command)
        {
            AppUser appUser = new AppUser()
            {
                UserName = command.UserName,
                Password = command.Password,
                CreatedDate = DateTime.Now
            };
            await _repository.CreateAsync(appUser);
        }
    }
}
