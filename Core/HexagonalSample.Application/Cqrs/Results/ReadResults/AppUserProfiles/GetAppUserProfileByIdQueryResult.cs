namespace HexagonalSample.Application.Cqrs.Results.ReadResults.AppUserProfiles
{
    public class GetAppUserProfileByIdQueryResult
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
