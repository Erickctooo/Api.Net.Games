using GamesDomain.Application.V1.Dto.Model.GetGames;
using System;
using System.Collections.Generic;
using System.Text;

namespace GamesDomain.Application.V1.Repository.Interfaces
{
    public interface IGamesRepository 
    {

        /// <summary>
        /// Obtiene la informacion del Juego.
        /// </summary>
        /// <param name="request">Información de los Juegos</param>
        /// <returns>Lista de Juegos</returns>
        public Task<IList<GetGamesResponse>> GetGames(GetGamesRequest request);
    }
}
