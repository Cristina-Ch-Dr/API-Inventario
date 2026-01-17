using API_Inventario.Models;

namespace API_Inventario.DAO {
    public interface IDAOProducto {
        Task<int> DeleteAsync(int id);
        Task<List<Producto>> GetAllAsync();
        Task<Producto?> GetByIdAsync(int id);
        Task<int> InsertAsync(Producto p);
        Task<int> UpdateAsync(Producto p);
    }
}