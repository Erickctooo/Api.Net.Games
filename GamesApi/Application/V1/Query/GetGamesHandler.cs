using GamesApi.Application.V1.Mapper;
using GamesDomain.Application.V1.Dto.Model.GetGames;
using GamesDomain.Application.V1.Repository.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GamesApi.Application.V1.Query.GetGames
{
    public class GetGamesHandler : IRequestHandler<GetGamesRequestApi, GetGamesResponseApi>
    {
        private readonly IGamesRepository _gamesRepository;

        public GetGamesHandler(IGamesRepository gamesRepository)
        {
            _gamesRepository = gamesRepository;
        }

        public async Task<GetGamesResponseApi> Handle(GetGamesRequestApi request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new Exception("La solicitud no puede ser nula");

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new Exception("El nombre no puede ser nulo o vacío");

            GetGamesRequest requestRepo = new GetGamesRequest
            {
                Name = request.Name
            };

            IList<GetGamesResponse> data = await _gamesRepository.GetGames(requestRepo);

            GetGamesResponseApi response = GamesMapper.MapToResponse(data);

            return response;
        }
    }
}