namespace HexagonalSample.Application.DtoClasses.AppUsers
{
    public class RemoveAppUserCommand
    {
        public RemoveAppUserCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
