using Microsoft.AspNetCore.Mvc;
using API_Inventario.DAO;
using API_Inventario.Models;

namespace API_Inventario.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase {
        private readonly IDAOCategoria _daoCategoria;

        public CategoriaController(IDAOCategoria daoCategoria) {
            _daoCategoria = daoCategoria;
        }

        // GET api/categoria
        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var categorias = await _daoCategoria.GetAllAsync();
            return Ok(categorias);
        }

        // GET api/categoria/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var categoria = await _daoCategoria.GetByIdAsync(id);

            if (categoria == null)
                return NotFound("Categoría no encontrada.");

            return Ok(categoria);
        }

        // POST api/categoria
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Categoria categoria) {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _daoCategoria.InsertAsync(categoria);
            return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, categoria);
        }

        // PUT api/categoria/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Categoria categoria) {
            if (id != categoria.Id)
                return BadRequest("El ID de la URL no coincide con el del cuerpo.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existente = await _daoCategoria.GetByIdAsync(id);
            if (existente == null)
                return NotFound("Categoría no encontrada.");

            await _daoCategoria.UpdateAsync(categoria);
            return Ok(categoria);
        }

        // DELETE api/categoria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            var existente = await _daoCategoria.GetByIdAsync(id);
            if (existente == null)
                return NotFound("Categoría no encontrada.");

            await _daoCategoria.DeleteAsync(id);
            return NoContent();
        }
    }
}

