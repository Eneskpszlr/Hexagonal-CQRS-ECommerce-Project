using HexagonalSample.Application.Cqrs.Queries.AppUsers;
using HexagonalSample.Application.Cqrs.Results.ReadResults.AppUsers;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.AppUsers
{
    public class GetAppUserByIdQueryHandler : IRequestHandler<GetAppUserByIdQuery, GetAppUserByIdQueryResult>
    {
        private readonly IAppUserRepository _repository;

        public GetAppUserByIdQueryHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetAppUserByIdQueryResult> Handle(GetAppUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(request.Id);

            if (user == null)
                return null;

            return new GetAppUserByIdQueryResult
            {
                Id = user.Id,
                UserName = user.UserName
            };
        }
    }
}
