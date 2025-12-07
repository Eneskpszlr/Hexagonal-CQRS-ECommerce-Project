namespace HexagonalSample.Application.DtoClasses.Orders
{
    public class RemoveOrderCommand
    {
        public RemoveOrderCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
