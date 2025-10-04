using CriptomonedasAPI_EF.Models;
using Microsoft.EntityFrameworkCore;

namespace CriptomonedasAPI_EF.Repositories
{
    public class CriptoRepository : ICriptoRepository
    {
        private CriptosContext _context;

        public CriptoRepository(CriptosContext context)
        {
            _context = context;
        }

        /// Obtiene una lista de criptomonedas por categoría cuyo valor fue actualizado en el último día.
       
        public async Task<List<Criptomoneda>> GetByCat(string categoria)
        {
            var criptos = await _context.Criptomonedas
                .Where(x => x.CategoriaNavigation.Nombre.Equals(categoria) && DateTime.Now.AddDays(-1) < x.UltimaActualizacion)
                .Include(x => x.CategoriaNavigation)
                .ToListAsync();
            return criptos;
        }

        /// Actualiza el valor actual de una criptomoneda si fue actualizada en el último día.
        public async Task<bool> Update(string simbolo, double nuevoValor)
        {
            if (string.IsNullOrWhiteSpace(simbolo))
                return false;

            var criptoU = await _context.Criptomonedas.FirstOrDefaultAsync(c => c.Simbolo == simbolo);
            if (criptoU != null && criptoU.UltimaActualizacion > DateTime.Now.AddDays(-1))
            {
                criptoU.ValorActual = nuevoValor;
                criptoU.UltimaActualizacion = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        /// Marca una criptomoneda como "NH" (no habilitada) en vez de eliminarla físicamente.
        public async Task<bool> Delete(int id)
        {
            var cripto = await GetById(id);
            if (cripto != null)
            {
                cripto.Estado = "NH";
                _context.Criptomonedas.Update(cripto);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        /// Obtiene una criptomoneda por su identificador único.

        public async Task<Criptomoneda?> GetById(int id)
        {
            return await _context.Criptomonedas.FindAsync(id);
        }

        /// Inserta una nueva criptomoneda en la base de datos.
        public async Task<bool> Insert(Criptomoneda cripto)
        {
            if (cripto == null)
                return false;

            await _context.Criptomonedas.AddAsync(cripto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
