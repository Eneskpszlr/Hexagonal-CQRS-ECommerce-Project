using HexagonalSample.Application.Cqrs.Commands.AppUsers;
using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUsers;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.Enums;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.AppUsers
{
    public class CreateAppUserCommandHandler : IRequestHandler<CreateAppUserCommand, CreateAppUserCommandResult>
    {
        private readonly IAppUserRepository _repository;

        public CreateAppUserCommandHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateAppUserCommandResult> Handle(CreateAppUserCommand request, CancellationToken cancellationToken)
        {
            var user = new AppUser
            {
                UserName = request.UserName,
                Password = request.Password,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(user);

            return new CreateAppUserCommandResult
            {
                Success = true,
                Message = "Kullanıcı başarıyla oluşturuldu.",
                EntityId = user.Id
            };
        }
    }
}
