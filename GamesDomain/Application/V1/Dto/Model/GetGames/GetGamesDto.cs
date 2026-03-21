

namespace GamesDomain.Application.V1.Dto.Model.GetGames
{
    public class GetGamesDto
    {
        public int Id { get; set; }
        public required string name { get; set; }
        public required string platform { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

    }
}
