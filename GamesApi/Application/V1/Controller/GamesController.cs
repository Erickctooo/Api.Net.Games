using GamesApi.Application.V1.Query.GetGames;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace GamesApi.Controllers.V1
{
    [ApiController]
    [Route("web/games/")]
    public class GamesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Obtener juegos por nombre
        /// </summary>
        /// <remarks>
        /// Este endpoint permite obtener el listado de juegos según el nombre ingresado.
        ///
        /// ### Sample request:
        ///     GetGames
        ///     GET /web/games/Elden Ring
        /// 
        /// </remarks>
        /// <response code="200">Genera la respuesta de forma correcta</response>
        /// <response code="400">La solicitud no pudo ser entendida por el servidor debido a una mala sintaxis.</response>
        /// <response code="404">Sin datos</response>
        /// <response code="500">Ocurrió un error interno en el servidor</response>
        [HttpGet("{Name}")]
        [ProducesResponseType(typeof(GetGamesResponseApi), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult> GetGames([FromRoute] GetGamesRequestApi request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }
    }
}