using HexagonalSample.Application.Cqrs.Results.WriteResults.Categories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Commands.Categories
{
    public class CreateCategoryCommand : IRequest<CreateCategoryCommandResult>
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }
}
