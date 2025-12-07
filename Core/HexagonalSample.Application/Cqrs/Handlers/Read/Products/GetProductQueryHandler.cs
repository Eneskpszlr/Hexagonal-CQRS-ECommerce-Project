using HexagonalSample.Application.Cqrs.Queries.Products;
using HexagonalSample.Application.Cqrs.Results.ReadResults.Products;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalSample.Application.Cqrs.Handlers.Read.Products
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, List<GetProductQueryResult>>
    {
        private readonly IProductRepository _repository;

        public GetProductQueryHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetProductQueryResult>> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.GetAllAsync();

            return list.Select(p => new GetProductQueryResult
            {
                Id = p.Id,
                ProductName = p.ProductName,
                UnitPrice = p.UnitPrice
            }).ToList();
        }
    }
}
