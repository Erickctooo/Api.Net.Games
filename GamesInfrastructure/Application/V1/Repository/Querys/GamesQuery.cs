using System;
using System.Collections.Generic;
using System.Text;

namespace GamesInfrastructure.Application.V1.Repository.Querys
{
    public static class GamesQuery
    {
        internal static string QueryGetGames = @"
            Select 
                Name as Name,
                Platform as Platform,
                Price as Price
            from Products
            where Name = @Name";
    }
}
