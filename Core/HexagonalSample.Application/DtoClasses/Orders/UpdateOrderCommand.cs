namespace HexagonalSample.Application.DtoClasses.Orders
{
    public class UpdateOrderCommand
    {
        public int Id { get; set; }
        public string ShippingAddress { get; set; }
        public int? AppUserId { get; set; }
    }
}
