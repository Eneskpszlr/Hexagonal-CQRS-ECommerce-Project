using HexagonalSample.Application.Cqrs.Commands.Categories;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Categories;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.Categories
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, UpdateCategoryCommandResult>
    {
        private readonly ICategoryRepository _repository;

        public UpdateCategoryCommandHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateCategoryCommandResult> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new UpdateCategoryCommandResult
                {
                    Success = false,
                    Message = "Kategori bulunamadı."
                };
            }

            var updated = new Category
            {
                Id = existing.Id,
                CategoryName = request.CategoryName,
                Description = request.Description,
                CreatedDate = existing.CreatedDate,
                UpdatedDate = DateTime.Now
            };

            await _repository.UpdateAsync(updated);

            return new UpdateCategoryCommandResult
            {
                Success = true,
                Message = "Kategori güncellendi.",
                EntityId = updated.Id
            };
        }
    }
}
