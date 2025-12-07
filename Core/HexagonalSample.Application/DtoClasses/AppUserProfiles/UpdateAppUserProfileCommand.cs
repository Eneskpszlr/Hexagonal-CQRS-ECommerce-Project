namespace HexagonalSample.Application.DtoClasses.AppUserProfiles
{
    public class UpdateAppUserProfileCommand
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int AppUserId { get; set; }
    }
}
