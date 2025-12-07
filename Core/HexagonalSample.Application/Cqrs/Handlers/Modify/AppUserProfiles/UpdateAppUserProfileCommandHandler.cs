using HexagonalSample.Application.Cqrs.Commands.AppUserProfiles;
using HexagonalSample.Application.Cqrs.Results.WriteResults.AppUserProfiles;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.AppUserProfiles
{
    public class UpdateAppUserProfileCommandHandler : IRequestHandler<UpdateAppUserProfileCommand, UpdateAppUserProfileCommandResult>
    {
        private readonly IAppUserProfileRepository _repository;

        public UpdateAppUserProfileCommandHandler(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateAppUserProfileCommandResult> Handle(UpdateAppUserProfileCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new UpdateAppUserProfileCommandResult
                {
                    Success = false,
                    Message = "Profil bulunamadı."
                };
            }

            var updated = new AppUserProfile
            {
                Id = existing.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                CreatedDate = existing.CreatedDate,
                UpdatedDate = DateTime.Now
            };

            await _repository.UpdateAsync(updated);

            return new UpdateAppUserProfileCommandResult
            {
                Success = true,
                Message = "Profil başarıyla güncellendi.",
                EntityId = updated.Id
            };
        }
    }
}
