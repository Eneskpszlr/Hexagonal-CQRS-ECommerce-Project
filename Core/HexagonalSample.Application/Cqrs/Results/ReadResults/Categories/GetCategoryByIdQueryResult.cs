namespace HexagonalSample.Application.Cqrs.Results.ReadResults.Categories
{
    public class GetCategoryByIdQueryResult
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }
}
