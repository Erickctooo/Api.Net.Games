using GamesApi.Application.V1.Query.GetGames;
using GamesDomain.Application.V1.Dto.Model.GetGames;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GamesApi.Application.V1.Mapper
{
    public static class GamesMapper
    {
        public static GetGamesResponseApi MapToResponse(IList<GetGamesResponse> data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "El parámetro 'data' no puede ser nulo.");

            return new GetGamesResponseApi
            {
                games = data.Select(item => new GameItemResponseApi
                {
                    Name = item.Name,
                    Platform = item.Platform,
                    Price = item.Price
                }).ToList(),
                httpCode = 200,
                httpMessage = "OK"
            };
        }
    }
}