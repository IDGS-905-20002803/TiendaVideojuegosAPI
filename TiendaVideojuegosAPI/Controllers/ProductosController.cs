using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaVideojuegosAPI.Models;

namespace TiendaVideojuegosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly TiendaContext _baseDatos;
        public ProductosController(TiendaContext baseDatos) => _baseDatos = baseDatos;

        // Lista completa  la Galería de Productos
        [HttpGet, Route("ListaProductos")]
        public async Task<IActionResult> Lista()
        {
            var productos = await _baseDatos.Productos
                .Include(p => p.Categoria)
                .ToListAsync();
            return Ok(productos);
        }

        //  Página Principal 
        [HttpGet, Route("ProductosDestacados")]
        public async Task<IActionResult> Destacados()
        {
            var productos = await _baseDatos.Productos
                .Include(p => p.Categoria)
                .Take(3)
                .ToListAsync();
            return Ok(productos);
        }

        [HttpGet, Route("ObtenerProducto/{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var producto = await _baseDatos.Productos.Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.ProductoId == id);
            if (producto == null) return BadRequest("No existe el producto con id: " + id);
            return Ok(producto);
        }

        [HttpPost, Route("AgregarProducto")]
        public async Task<IActionResult> Agregar([FromBody] Producto request)
        {
            await _baseDatos.Productos.AddAsync(request);
            await _baseDatos.SaveChangesAsync();
            return Ok(request);
        }

        [HttpPut, Route("ModificarProducto/{id:int}")]
        public async Task<IActionResult> Modificar(int id, [FromBody] Producto request)
        {
            var p = await _baseDatos.Productos.FindAsync(id);
            if (p == null) return BadRequest("No existe el producto con id: " + id);

            p.Nombre = request.Nombre;
            p.Descripcion = request.Descripcion;
            p.Precio = request.Precio;
            p.Imagen = request.Imagen;
            p.CategoriaId = request.CategoriaId;

            await _baseDatos.SaveChangesAsync();
            return Ok(p);
        }

        [HttpDelete, Route("EliminarProducto/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var p = await _baseDatos.Productos.FindAsync(id);
            if (p == null) return BadRequest("No existe el producto con id: " + id);

            _baseDatos.Productos.Remove(p);
            await _baseDatos.SaveChangesAsync();
            return Ok();
        }
    }
}