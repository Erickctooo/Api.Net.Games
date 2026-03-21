using System;
using System.Collections.Generic;
using System.Text;

namespace GamesDomain.Application.V1.Dto.Model.GetGames
{
    public class GetGamesResponse
    {
        public required string Name { get; set; }
        public required string Platform { get; set; }
        public decimal Price { get; set; }
    }
}
