using HexagonalSample.Application.Cqrs.Commands.Products;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Products;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.Products
{
    public class RemoveProductCommandHandler : IRequestHandler<RemoveProductCommand, RemoveProductCommandResult>
    {
        private readonly IProductRepository _repository;

        public RemoveProductCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveProductCommandResult> Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);

            if (existing == null)
            {
                return new RemoveProductCommandResult
                {
                    Success = false,
                    Message = "Ürün bulunamadı."
                };
            }

            await _repository.DeleteAsync(existing);

            return new RemoveProductCommandResult
            {
                Success = true,
                Message = "Ürün başarıyla silindi.",
                EntityId = existing.Id
            };
        }
    }
}
