using HexagonalSample.Application.Cqrs.Results.WriteResults.Categories;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Commands.Categories
{
    public class UpdateCategoryCommand : IRequest<UpdateCategoryCommandResult>
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }
}
