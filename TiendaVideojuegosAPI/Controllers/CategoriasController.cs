using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaVideojuegosAPI.Models;

namespace TiendaVideojuegosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly TiendaContext _baseDatos;
        public CategoriasController(TiendaContext baseDatos) => _baseDatos = baseDatos;

        [HttpGet, Route("ListaCategorias")]
        public async Task<IActionResult> Lista()
        {
            var categorias = await _baseDatos.Categorias.ToListAsync();
            return Ok(categorias);
        }
    }
}