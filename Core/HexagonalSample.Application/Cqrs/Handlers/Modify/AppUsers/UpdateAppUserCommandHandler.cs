using HexagonalSample.Application.Cqrs.Commands.AppUsers;
using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUsers;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.AppUsers
{
    public class UpdateAppUserCommandHandler : IRequestHandler<UpdateAppUserCommand, UpdateAppUserCommandResult>
    {
        private readonly IAppUserRepository _repository;

        public UpdateAppUserCommandHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateAppUserCommandResult> Handle(UpdateAppUserCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new UpdateAppUserCommandResult
                {
                    Success = false,
                    Message = "Kullanıcı bulunamadı."
                };
            }

            var updated = new AppUser
            {
                Id = existing.Id,
                UserName = request.UserName,
                Password = request.Password,
                CreatedDate = existing.CreatedDate,
                UpdatedDate = DateTime.Now
            };

            await _repository.UpdateAsync(updated);

            return new UpdateAppUserCommandResult
            {
                Success = true,
                Message = "Kullanıcı başarıyla güncellendi.",
                EntityId = updated.Id
            };
        }
    }
}
