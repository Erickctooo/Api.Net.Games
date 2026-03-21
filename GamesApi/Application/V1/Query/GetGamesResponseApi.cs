namespace GamesApi.Application.V1.Query.GetGames
{
    public class GetGamesResponseApi
    {
        public IList<GameItemResponseApi> games { get; set; } = new List<GameItemResponseApi>();
        public int httpCode { get; set; }
        public string httpMessage { get; set; } = string.Empty;
    }
    public class GameItemResponseApi
    {
        public required string Name { get; set; }
        public required string Platform { get; set; }
        public decimal Price { get; set; }
    }
}