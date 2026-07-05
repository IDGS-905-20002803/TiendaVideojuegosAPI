using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TiendaVideojuegosAPI.Migrations
{
    /// <inheritdoc />
    public partial class InicialTienda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categoria",
                columns: table => new
                {
                    CategoriaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categoria", x => x.CategoriaId);
                });

            migrationBuilder.CreateTable(
                name: "Producto",
                columns: table => new
                {
                    ProductoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Imagen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Producto", x => x.ProductoId);
                    table.ForeignKey(
                        name: "FK_Producto_Categoria_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categoria",
                        principalColumn: "CategoriaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categoria",
                columns: new[] { "CategoriaId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Acción" },
                    { 2, "Deportes" },
                    { 3, "Aventura" },
                    { 4, "Estrategia" }
                });

            migrationBuilder.InsertData(
                table: "Producto",
                columns: new[] { "ProductoId", "CategoriaId", "Descripcion", "Imagen", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, 4, "Estrategia militar en tiempo real", "https://placehold.co/300x200?text=Guerra+Total+3", "Guerra Total 3", 899.00m },
                    { 2, 1, "Carreras arcade de alta velocidad", "https://placehold.co/300x200?text=Furia+Veloz", "Furia Veloz", 749.00m },
                    { 3, 2, "Simulador de fútbol profesional", "https://placehold.co/300x200?text=Gol+de+Oro", "Gol de Oro", 999.00m },
                    { 4, 3, "Explora un mundo abierto lleno de misterios", "https://placehold.co/300x200?text=Isla+Perdida", "Isla Perdida", 849.00m },
                    { 5, 1, "Shooter táctico por equipos", "https://placehold.co/300x200?text=Comando+Nocturno", "Comando Nocturno", 799.00m },
                    { 6, 4, "Construye y gestiona tu propio imperio", "https://placehold.co/300x200?text=Reino+Eterno", "Reino Eterno", 699.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Producto_CategoriaId",
                table: "Producto",
                column: "CategoriaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Producto");

            migrationBuilder.DropTable(
                name: "Categoria");
        }
    }
}
