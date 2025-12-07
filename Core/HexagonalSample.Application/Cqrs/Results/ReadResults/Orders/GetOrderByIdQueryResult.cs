namespace HexagonalSample.Application.Cqrs.Results.ReadResults.Orders
{
    public class GetOrderByIdQueryResult
    {
        public int Id { get; set; }
        public string ShippingAddress { get; set; }
        public int AppUserId { get; set; }
    }
}
