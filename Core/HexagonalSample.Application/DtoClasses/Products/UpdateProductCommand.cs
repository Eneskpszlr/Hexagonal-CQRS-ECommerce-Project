namespace HexagonalSample.Application.DtoClasses.Products
{
    public class UpdateProductCommand
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int? CategoryId { get; set; }
    }
}
