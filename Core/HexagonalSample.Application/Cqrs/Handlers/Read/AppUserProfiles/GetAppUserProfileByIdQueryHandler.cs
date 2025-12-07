using HexagonalSample.Application.Cqrs.Queries.AppUserProfiles;
using HexagonalSample.Application.Cqrs.Results.ReadResults.AppUserProfiles;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.AppUserProfiles
{
    public class GetAppUserProfileByIdQueryHandler : IRequestHandler<GetAppUserProfileByIdQuery, GetAppUserProfileByIdQueryResult>
    {
        private readonly IAppUserProfileRepository _repository;

        public GetAppUserProfileByIdQueryHandler(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetAppUserProfileByIdQueryResult> Handle(GetAppUserProfileByIdQuery request, CancellationToken cancellationToken)
        {
            var profile = await _repository.GetByIdAsync(request.Id);

            if (profile == null)
                return null;

            return new GetAppUserProfileByIdQueryResult
            {
                Id = profile.Id,
                FirstName = profile.FirstName,
                LastName = profile.LastName
            };
        }
    }
}
