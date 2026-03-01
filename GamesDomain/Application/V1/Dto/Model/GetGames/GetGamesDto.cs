

namespace GamesDomain.Application.V1.Dto.Model.GetGames
{
    public class GetGamesDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Plataforma { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

    }
}
