using HexagonalSample.Application.Cqrs.Commands.Products;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Products;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.Products
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, UpdateProductCommandResult>
    {
        private readonly IProductRepository _repository;

        public UpdateProductCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateProductCommandResult> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new UpdateProductCommandResult
                {
                    Success = false,
                    Message = "Ürün bulunamadı."
                };
            }

            var updated = new Product
            {
                Id = existing.Id,
                ProductName = request.ProductName,
                UnitPrice = request.UnitPrice,
                CategoryId = request.CategoryId,
                CreatedDate = existing.CreatedDate,
                UpdatedDate = DateTime.Now
            };

            await _repository.UpdateAsync(updated);

            return new UpdateProductCommandResult
            {
                Success = true,
                Message = "Ürün başarıyla güncellendi.",
                EntityId = updated.Id
            };
        }
    }
}
