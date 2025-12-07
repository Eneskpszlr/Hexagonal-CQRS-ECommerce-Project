using HexagonalSample.Application.Cqrs.Results.ReadResults.AppUsers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Queries.AppUsers
{
    public class GetAppUserQuery : IRequest<List<GetAppUserQueryResult>>
    {
    }
}
