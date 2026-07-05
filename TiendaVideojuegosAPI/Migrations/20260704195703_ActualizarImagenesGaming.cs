using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVideojuegosAPI.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarImagenesGaming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 1,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/gaming,war,tank");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 2,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/gaming,racecar,neon");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 3,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/gaming,soccer,videogame");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 4,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/gaming,jungle,adventure");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 5,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/gaming,soldier,neon");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 6,
                column: "Imagen",
                value: "https://loremflickr.com/300/200/gaming,castle,fantasy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
