using HexagonalSample.Application.PrimaryPorts.ProductPorts;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.ProductUseCases
{
    public class GetProductByIdUseCase : IGetProductByIdUseCase
    {
        private readonly IProductRepository _repository;
        public GetProductByIdUseCase(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task<Product> ExecuteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                throw new Exception("Ürün bulunamadı");
            return product;
        }
    }
}
