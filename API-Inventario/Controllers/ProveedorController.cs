using Microsoft.AspNetCore.Mvc;
using API_Inventario.DAO;
using API_Inventario.Models;

namespace API_Inventario.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedorController : ControllerBase {
        private readonly IDAOProveedor _daoProveedor;

        public ProveedorController(IDAOProveedor daoProveedor) {
            _daoProveedor = daoProveedor;
        }

        // GET api/proveedor
        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var proveedores = await _daoProveedor.GetAllAsync();
            return Ok(proveedores);
        }

        // GET api/proveedor/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var proveedor = await _daoProveedor.GetByIdAsync(id);

            if (proveedor == null)
                return NotFound("Proveedor no encontrado.");

            return Ok(proveedor);
        }

        // POST api/proveedor
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Proveedor proveedor) {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _daoProveedor.InsertAsync(proveedor);
            return CreatedAtAction(nameof(GetById), new { id = proveedor.Id }, proveedor);
        }

        // PUT api/proveedor/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Proveedor proveedor) {
            if (id != proveedor.Id)
                return BadRequest("El ID de la URL no coincide con el del cuerpo.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existente = await _daoProveedor.GetByIdAsync(id);
            if (existente == null)
                return NotFound("Proveedor no encontrado.");

            await _daoProveedor.UpdateAsync(proveedor);
            return Ok(proveedor);
        }

        // DELETE api/proveedor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            var existente = await _daoProveedor.GetByIdAsync(id);
            if (existente == null)
                return NotFound("Proveedor no encontrado.");

            await _daoProveedor.DeleteAsync(id);
            return NoContent();
        }
    }
}
