using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using GamesDomain.Application.V1.Dto.Model.GetGames;
using GamesDomain.Application.V1.Repository.Interfaces;

namespace GamesInfrastructure.Application.V1.Repository
{
    public class GamesRepository : IGamesRepository
    {
        private readonly string _connectionString;

        public GamesRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IList<GetGamesResponse>> GetGames(GetGamesRequest request)
        {
            if (request == null)
                throw new Exception("Request can't be null");

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new Exception("Name can't be null or empty");

            object param = new
            {
                Name = request.Name
            };

            string baseSql = Querys.GamesQuery.QueryGetGames;

            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<GetGamesResponse>(baseSql, param);

            return result.AsList();
        }
    }
}