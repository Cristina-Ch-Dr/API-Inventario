using API_Inventario.Models;

namespace API_Inventario.DAO {
    public interface IDAOProveedor {
        Task DeleteAsync(int id);
        Task<List<Proveedor>> GetAllAsync();
        Task<Proveedor?> GetByIdAsync(int id);
        Task InsertAsync(Proveedor proveedor);
        Task<bool> TieneProductosAsync(int proveedorId);
        Task UpdateAsync(Proveedor proveedor);
    }
}