using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVideojuegosAPI.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarImagenesGamingDos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 1,
                column: "Imagen",
                value: "https://i.ytimg.com/vi/ADcRgYwxTvY/hq720.jpg?sqp=-oaymwEhCK4FEIIDSFryq4qpAxMIARUAAAAAGAElAADIQj0AgKJD&rs=AOn4CLCkk9E9r2yIw9SvpER6TOSBmEoL-g");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 2,
                column: "Imagen",
                value: "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/465200/header.jpg?t=1773911906");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 3,
                column: "Imagen",
                value: "https://goldeoro.net.ar/logo_gol_de_oro.png");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 4,
                column: "Imagen",
                value: "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTsAznpVUGEpgt1GLuSF9ToWFhQtP-I1dfXbYAp7Ld5iw&s");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 5,
                column: "Imagen",
                value: "https://play-lh.googleusercontent.com/lDU79UniuoA2MA7qxOAVCVNp7gOvtKSrShrkyYXxQVYJt1p4a7VquPjC1nDWjHBOPtpQWL_IT04KBLnZKcqXVoc=w526-h296-rw");

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "ProductoId",
                keyValue: 6,
                column: "Imagen",
                value: "https://play-lh.googleusercontent.com/GhcfZncLHjIeTjrrmfVmnlQsQuvrZEIpHeN0QB6_qkcBqMRTv_czEJV8lH_wfqn56mEWkqc2hzyHfpkCGd2H-A=w526-h296-rw");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
