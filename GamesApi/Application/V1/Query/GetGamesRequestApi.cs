using GamesApi.Application.V1.Query;
using MediatR;
using System.Collections.Generic;

namespace GamesApi.Application.V1.Query.GetGames
{
    public class GetGamesRequestApi : IRequest<GetGamesResponseApi>
    {
        public required string Name { get; set; }
    }
}