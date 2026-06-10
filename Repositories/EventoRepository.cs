using ApiConciertosANF.Data;
using ApiConciertosANF.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiConciertosANF.Repositories
{
    public class EventoRepository
    {
        private readonly ConciertosContext _context;

        public EventoRepository(ConciertosContext context)
        {
            _context = context;
        }

        public async Task<List<Evento>> GetEventosAsync()
        {
            return await _context.Eventos.ToListAsync();
        }

        public async Task<List<Evento>> GetEventosPorCategoriaAsync(int idcategoria)
        {
            return await _context.Eventos.Where(e => e.IdCategoria == idcategoria).ToListAsync();
        }
    }
}
