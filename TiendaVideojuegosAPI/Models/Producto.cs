using Azure.Identity;
using System.Text.Json.Serialization;

namespace TiendaVideojuegosAPI.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Imagen { get; set; } = string.Empty;

        public int CategoriaId { get; set; }

        [JsonIgnore]
        public virtual Categoria? Categoria {  get; set; }
    }
}
