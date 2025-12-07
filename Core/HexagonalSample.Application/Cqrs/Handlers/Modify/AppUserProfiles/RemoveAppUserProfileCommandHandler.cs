using HexagonalSample.Application.Cqrs.Commands.AppUserProfiles;
using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUserProfiles;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.AppUserProfiles
{
    public class RemoveAppUserProfileCommandHandler : IRequestHandler<RemoveAppUserProfileCommand, RemoveAppUserProfileCommandResult>
    {
        private readonly IAppUserProfileRepository _repository;

        public RemoveAppUserProfileCommandHandler(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveAppUserProfileCommandResult> Handle(RemoveAppUserProfileCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new RemoveAppUserProfileCommandResult
                {
                    Success = false,
                    Message = "Profil bulunamadı."
                };
            }

            await _repository.DeleteAsync(existing);

            return new RemoveAppUserProfileCommandResult
            {
                Success = true,
                Message = "Profil başarıyla silindi.",
                EntityId = existing.Id
            };
        }
    }
}
