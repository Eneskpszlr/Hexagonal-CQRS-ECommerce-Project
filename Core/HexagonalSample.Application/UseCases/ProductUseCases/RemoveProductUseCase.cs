using HexagonalSample.Application.PrimaryPorts.ProductPorts;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.UseCases.ProductUseCases
{
    public class RemoveProductUseCase : IRemoveProductUseCase
    {
        private readonly IProductRepository _repository;
        public RemoveProductUseCase(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task ExecuteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                throw new Exception("Ürün bulunamadı");
            await _repository.DeleteAsync(product);
        }
    }
}
