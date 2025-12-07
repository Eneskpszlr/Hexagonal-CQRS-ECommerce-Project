using HexagonalSample.Application.Cqrs.Results.ReadResults.AppUsers;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Queries.AppUsers
{
    public class GetAppUserByIdQuery : IRequest<GetAppUserByIdQueryResult>
    {
        public GetAppUserByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
