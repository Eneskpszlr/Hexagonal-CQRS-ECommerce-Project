using HexagonalSample.Application.PrimaryPorts.ProductPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.ProductUseCases
{
    public class GetAllProductUseCase : IGetAllProductUseCase
    {
        private readonly IProductRepository _repository;
        public GetAllProductUseCase(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<Product>> ExecuteAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
