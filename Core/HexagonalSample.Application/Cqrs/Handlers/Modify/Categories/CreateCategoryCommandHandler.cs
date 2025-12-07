using HexagonalSample.Application.Cqrs.Commands.Categories;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Categories;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.Categories
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CreateCategoryCommandResult>
    {
        private readonly ICategoryRepository _repository;

        public CreateCategoryCommandHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateCategoryCommandResult> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = new Category
            {
                CategoryName = request.CategoryName,
                Description = request.Description,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(entity);

            return new CreateCategoryCommandResult
            {
                Success = true,
                Message = "Kategori başarıyla oluşturuldu.",
                EntityId = entity.Id
            };
        }
    }
}
