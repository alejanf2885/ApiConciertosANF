using ApiConciertosANF.Data;
using ApiConciertosANF.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiConciertosANF.Repositories
{
    public class CategoriaRepository
    {
        private readonly ConciertosContext _context;

        public CategoriaRepository(ConciertosContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> GetCategoriasAsync()
        {
            return await _context.Categorias.ToListAsync();
        }
    }
}
