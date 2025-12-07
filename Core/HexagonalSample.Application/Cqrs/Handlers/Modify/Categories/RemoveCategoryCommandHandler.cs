using HexagonalSample.Application.Cqrs.Commands.Categories;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Categories;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.Categories
{
    public class RemoveCategoryCommandHandler : IRequestHandler<RemoveCategoryCommand, RemoveCategoryCommandResult>
    {
        private readonly ICategoryRepository _repository;

        public RemoveCategoryCommandHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveCategoryCommandResult> Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new RemoveCategoryCommandResult
                {
                    Success = false,
                    Message = "Kategori bulunamadı."
                };
            }

            await _repository.DeleteAsync(existing);

            return new RemoveCategoryCommandResult
            {
                Success = true,
                Message = "Kategori silindi.",
                EntityId = existing.Id
            };
        }
    }
}
