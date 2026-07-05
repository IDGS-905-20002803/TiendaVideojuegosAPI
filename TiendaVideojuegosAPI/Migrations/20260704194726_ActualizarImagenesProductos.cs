using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVideojuegosAPI.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarImagenesProductos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 1,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/strategy,war");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 2,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/racing,car");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 3,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/soccer,stadium");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 4,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/island,jungle");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 5,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/soldier,night");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 6,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/castle,kingdom");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 1,
                column: "Imagen",
                value: "https://placehold.co/300x200?text=Guerra+Total+3");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 2,
                column: "Imagen",
                value: "https://placehold.co/300x200?text=Furia+Veloz");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 3,
                column: "Imagen",
                value: "https://placehold.co/300x200?text=Gol+de+Oro");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 4,
                column: "Imagen",
                value: "https://placehold.co/300x200?text=Isla+Perdida");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 5,
                column: "Imagen",
                value: "https://placehold.co/300x200?text=Comando+Nocturno");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 6,
                column: "Imagen",
                value: "https://placehold.co/300x200?text=Reino+Eterno");
        }
    }
}
