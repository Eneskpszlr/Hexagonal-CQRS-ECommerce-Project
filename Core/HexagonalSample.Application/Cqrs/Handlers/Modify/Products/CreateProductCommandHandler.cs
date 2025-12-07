using HexagonalSample.Application.Cqrs.Commands.Products;
using HexagonalSample.Application.Cqrs.Results.WriteResults.Products;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.Cqrs.Handlers.Modify.Products
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, CreateProductCommandResult>
    {
        private readonly IProductRepository _repository;

        public CreateProductCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateProductCommandResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                ProductName = request.ProductName,
                UnitPrice = request.UnitPrice,
                CategoryId = request.CategoryId,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(product);

            return new CreateProductCommandResult
            {
                Success = true,
                Message = "Ürün başarıyla oluşturuldu.",
                EntityId = product.Id
            };
        }
    }
}
