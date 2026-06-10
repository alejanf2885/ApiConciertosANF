using ApiConciertosANF.Models;
using ApiConciertosANF.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiConciertosANF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventosController : ControllerBase
    {
        private readonly EventoRepository _repo;

        public EventosController(EventoRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Evento>>> GetEventos()
        {
            return await _repo.GetEventosAsync();
        }

        [HttpGet("categoria/{idcategoria}")]
        public async Task<ActionResult<List<Evento>>> GetEventosPorCategoria(int idcategoria)
        {
            return await _repo.GetEventosPorCategoriaAsync(idcategoria);
        }
    }
}
