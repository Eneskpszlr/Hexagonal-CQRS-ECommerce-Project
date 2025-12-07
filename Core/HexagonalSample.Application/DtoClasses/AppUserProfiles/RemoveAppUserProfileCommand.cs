namespace HexagonalSample.Application.DtoClasses.AppUserProfiles
{
    public class RemoveAppUserProfileCommand
    {
        public RemoveAppUserProfileCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
