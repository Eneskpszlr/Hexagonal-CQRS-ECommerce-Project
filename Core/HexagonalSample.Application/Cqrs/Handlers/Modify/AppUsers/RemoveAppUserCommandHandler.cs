using HexagonalSample.Application.Cqrs.Commands.AppUsers;
using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUsers;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.AppUsers
{
    public class RemoveAppUserCommandHandler : IRequestHandler<RemoveAppUserCommand, RemoveAppUserCommandResult>
    {
        private readonly IAppUserRepository _repository;

        public RemoveAppUserCommandHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveAppUserCommandResult> Handle(RemoveAppUserCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new RemoveAppUserCommandResult
                {
                    Success = false,
                    Message = "Kullanıcı bulunamadı."
                };
            }

            await _repository.DeleteAsync(existing);

            return new RemoveAppUserCommandResult
            {
                Success = true,
                Message = "Kullanıcı başarıyla silindi.",
                EntityId = existing.Id
            };
        }
    }
}
