using API_Inventario.Models;

namespace API_Inventario.DAO {
    public interface IDAOCategoria {
        Task DeleteAsync(int id);
        Task<List<Categoria>> GetAllAsync();
        Task<Categoria?> GetByIdAsync(int id);
        Task InsertAsync(Categoria categoria);
        Task<bool> TieneProductosAsync(int categoriaId);
        Task UpdateAsync(Categoria categoria);
    }
}