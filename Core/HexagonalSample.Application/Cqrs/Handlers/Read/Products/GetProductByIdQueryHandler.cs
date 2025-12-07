using HexagonalSample.Application.Cqrs.Queries.Products;
using HexagonalSample.Application.Cqrs.Results.ReadResults.Products;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.Products
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, GetProductByIdQueryResult>
    {
        private readonly IProductRepository _repository;

        public GetProductByIdQueryHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetProductByIdQueryResult> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                return null;

            return new GetProductByIdQueryResult
            {
                Id = entity.Id,
                ProductName = entity.ProductName,
                UnitPrice = entity.UnitPrice
            };
        }
    }
}
