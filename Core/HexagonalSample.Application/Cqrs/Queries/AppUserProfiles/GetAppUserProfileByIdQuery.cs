using HexagonalSample.Application.Cqrs.Results.ReadResults.AppUserProfiles;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Queries.AppUserProfiles
{
    public class GetAppUserProfileByIdQuery : IRequest<GetAppUserProfileByIdQueryResult>
    {
        public GetAppUserProfileByIdQuery(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}
