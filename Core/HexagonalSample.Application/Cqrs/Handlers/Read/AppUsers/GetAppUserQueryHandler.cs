using HexagonalSample.Application.Cqrs.Queries.AppUsers;
using HexagonalSample.Application.Cqrs.Results.ReadResults.AppUsers;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.AppUsers
{
    public class GetAppUserQueryHandler : IRequestHandler<GetAppUserQuery, List<GetAppUserQueryResult>>
    {
        private readonly IAppUserRepository _repository;

        public GetAppUserQueryHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAppUserQueryResult>> Handle(GetAppUserQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.GetAllAsync();

            return list.Select(u => new GetAppUserQueryResult
            {
                Id = u.Id,
                UserName = u.UserName
            }).ToList();
        }
    }
}
