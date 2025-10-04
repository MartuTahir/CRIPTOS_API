using CriptomonedasAPI_EF.Models;

namespace CriptomonedasAPI_EF.Services
{
    public interface ICriptoService
    {
        Task<List<CriptoDto>> GetByCat(string categoria);
        Task<bool> Update(string simbolo, double nuevoValor);
        Task<bool> Insert(CriptoDto cripto);
        Task<bool> Delete(int id);
        Task<Criptomoneda?> GetById(int id);
    }
}
