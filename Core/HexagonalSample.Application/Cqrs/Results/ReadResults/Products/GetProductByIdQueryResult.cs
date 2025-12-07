namespace HexagonalSample.Application.Cqrs.Results.ReadResults.Products
{
    public class GetProductByIdQueryResult
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public decimal UnitPrice { get; set; }

    }
}
