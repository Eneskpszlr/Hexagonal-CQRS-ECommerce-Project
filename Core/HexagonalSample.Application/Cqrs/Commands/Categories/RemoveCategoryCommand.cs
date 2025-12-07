using HexagonalSample.Application.Cqrs.Results.WriteResults.Categories;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.Categories
{
    public class RemoveCategoryCommand : IRequest<RemoveCategoryCommandResult>
    {
        public int Id { get; }

        public RemoveCategoryCommand(int id)
        {
            Id = id;
        }
    }
}
