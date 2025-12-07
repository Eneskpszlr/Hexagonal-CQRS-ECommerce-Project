using HexagonalSample.Application.Cqrs.Queries.AppUserProfiles;
using HexagonalSample.Application.Cqrs.Results.ReadResults.AppUserProfiles;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.AppUserProfiles
{
    public class GetAppUserProfileListQueryHandler : IRequestHandler<GetAppUserProfileQuery, List<GetAppUserProfileQueryResult>>
    {
        private readonly IAppUserProfileRepository _repository;

        public GetAppUserProfileListQueryHandler(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAppUserProfileQueryResult>> Handle(GetAppUserProfileQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.GetAllAsync();

            return list.Select(p => new GetAppUserProfileQueryResult
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
            }).ToList();
        }
    }
}
