using CriptomonedasAPI_EF.Models;
using CriptomonedasAPI_EF.Repositories;

namespace CriptomonedasAPI_EF.Services
{
    public class CriptoService : ICriptoService
    {
        private ICriptoRepository _repository;

        public CriptoService(ICriptoRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                return await _repository.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar la criptomoneda", ex);
            }
        }

        public async Task<List<CriptoDto>> GetByCat(string categoria)
        {
            try
            {
                var criptos = await _repository.GetByCat(categoria);
                return criptos.Select(c => new CriptoDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Simbolo = c.Simbolo,
                    ValorActual = c.ValorActual,
                    UltimaActualizacion = c.UltimaActualizacion,
                    Categoria = c.Categoria,
                    Estado = c.Estado
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las criptomonedas", ex);
            }
        }

        public async Task<Criptomoneda?> GetById(int id)
        {
            try
            {
                return await _repository.GetById(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la criptomoneda", ex);
            }
        }

        public Task<bool> Insert(CriptoDto cripto)
        {
            try
            {
                var nuevaCripto = new Criptomoneda
                {
                    Nombre = cripto.Nombre,
                    Simbolo = cripto.Simbolo,
                    ValorActual = cripto.ValorActual,
                    UltimaActualizacion = DateTime.Now,
                    Categoria = cripto.Categoria,
                    Estado = cripto.Estado
                };
                return _repository.Insert(nuevaCripto);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar la criptomoneda", ex);
            }
        }

        public async Task<bool> Update(string simbolo, double nuevoValor)
        {
            try
            {
                return await _repository.Update(simbolo, nuevoValor);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar la criptomoneda", ex);
            }
        }
    }
}
