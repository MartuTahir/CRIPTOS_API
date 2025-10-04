using CriptomonedasAPI_EF.Models;

namespace CriptomonedasAPI_EF.Repositories
{
    public interface ICriptoRepository
    {
        Task<List<Criptomoneda>> GetByCat(string categoria);
        Task<bool> Update(string simbolo, double nuevoValor);
        Task<bool> Insert(Criptomoneda cripto);
        Task<bool> Delete(int id);
        Task<Criptomoneda?> GetById(int id);
    }
}
