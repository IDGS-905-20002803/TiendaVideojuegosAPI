using Microsoft.EntityFrameworkCore;
using TiendaVideojuegosAPI.Models;

namespace TiendaVideojuegosAPI
{
    public class TiendaContext : DbContext
    {
        public TiendaContext(DbContextOptions<TiendaContext> options) : base(options) { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>(c =>
            {
                c.ToTable("Categoria");
                c.HasKey(p => p.CategoriaId);
                c.Property(p => p.Nombre).IsRequired().HasMaxLength(100);

                c.HasData(
                    new Categoria { CategoriaId = 1, Nombre = "Acción" },
                    new Categoria { CategoriaId = 2, Nombre = "Deportes" },
                    new Categoria { CategoriaId = 3, Nombre = "Aventura" },
                    new Categoria { CategoriaId = 4, Nombre = "Estrategia" }
                );
            });

            modelBuilder.Entity<Producto>(p =>
            {
                p.ToTable("Producto");
                p.HasKey(x => x.ProductoId);
                p.Property(x => x.Nombre).IsRequired().HasMaxLength(150);
                p.Property(x => x.Precio).HasColumnType("decimal(10,2)");

                p.HasOne(x => x.Categoria)
                 .WithMany(x => x.Productos)
                 .HasForeignKey(x => x.CategoriaId);

                p.HasData(
                new Producto { ProductoId = 1, Nombre = "Guerra Total 3", Descripcion = "Estrategia militar en tiempo real", Precio = 899.00m, Imagen = "https://i.ytimg.com/vi/ADcRgYwxTvY/hq720.jpg?sqp=-oaymwEhCK4FEIIDSFryq4qpAxMIARUAAAAAGAElAADIQj0AgKJD&rs=AOn4CLCkk9E9r2yIw9SvpER6TOSBmEoL-g", CategoriaId = 4 },
                new Producto { ProductoId = 2, Nombre = "Furia Veloz", Descripcion = "Carreras arcade de alta velocidad", Precio = 749.00m, Imagen = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/465200/header.jpg?t=1773911906", CategoriaId = 1 },
                new Producto { ProductoId = 3, Nombre = "Gol de Oro", Descripcion = "Simulador de fútbol profesional", Precio = 999.00m, Imagen = "https://goldeoro.net.ar/logo_gol_de_oro.png", CategoriaId = 2 },
                new Producto { ProductoId = 4, Nombre = "Isla Perdida", Descripcion = "Explora un mundo abierto lleno de misterios", Precio = 849.00m, Imagen = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTsAznpVUGEpgt1GLuSF9ToWFhQtP-I1dfXbYAp7Ld5iw&s", CategoriaId = 3 },
                new Producto { ProductoId = 5, Nombre = "Comando Nocturno", Descripcion = "Shooter táctico por equipos", Precio = 799.00m, Imagen = "https://play-lh.googleusercontent.com/lDU79UniuoA2MA7qxOAVCVNp7gOvtKSrShrkyYXxQVYJt1p4a7VquPjC1nDWjHBOPtpQWL_IT04KBLnZKcqXVoc=w526-h296-rw", CategoriaId = 1 },
                new Producto { ProductoId = 6, Nombre = "Reino Eterno", Descripcion = "Construye y gestiona tu propio imperio", Precio = 699.00m, Imagen = "https://play-lh.googleusercontent.com/GhcfZncLHjIeTjrrmfVmnlQsQuvrZEIpHeN0QB6_qkcBqMRTv_czEJV8lH_wfqn56mEWkqc2hzyHfpkCGd2H-A=w526-h296-rw", CategoriaId = 4 }
            );
            });
        }
    }
}