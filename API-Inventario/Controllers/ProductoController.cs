using API_Inventario.DAO;
using API_Inventario.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_Inventario.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase {
        private readonly IDAOProducto _daoProducto;

        public ProductoController(IDAOProducto daoProducto) {
            _daoProducto = daoProducto;
        }

        // GET api/producto
        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var productos = await _daoProducto.GetAllAsync();
            return Ok(productos);
        }

        // GET api/producto/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var producto = await _daoProducto.GetByIdAsync(id);

            if (producto == null)
                return NotFound("Producto no encontrado.");

            return Ok(producto);
        }

        // POST api/producto
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Producto producto) {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _daoProducto.InsertAsync(producto);
            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }

        // PUT api/producto/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Producto producto) {
            if (id != producto.Id)
                return BadRequest("El ID de la URL no coincide con el del cuerpo.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existente = await _daoProducto.GetByIdAsync(id);
            if (existente == null)
                return NotFound("Producto no encontrado.");

            await _daoProducto.UpdateAsync(producto);
            return Ok(producto);
        }

        // DELETE api/producto/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            var existente = await _daoProducto.GetByIdAsync(id);
            if (existente == null)
                return NotFound("Producto no encontrado.");

            await _daoProducto.DeleteAsync(id);
            return NoContent();
        }
    }
}
