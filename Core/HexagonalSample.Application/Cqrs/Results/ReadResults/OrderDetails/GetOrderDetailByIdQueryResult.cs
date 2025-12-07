namespace HexagonalSample.Application.Cqrs.Results.ReadResults.OrderDetails
{
    public class GetOrderDetailByIdQueryResult
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int OrderId { get; set; }
    }
}
