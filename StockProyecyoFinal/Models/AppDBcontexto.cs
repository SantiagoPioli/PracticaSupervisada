using Microsoft.EntityFrameworkCore;
using StockProyecyoFinal.Models.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace StockProyecyoFinal.Models
{
    public class AppDBcontexto : IdentityDbContext<ApplicationUser>
    {
        public AppDBcontexto(DbContextOptions<AppDBcontexto> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }
        public DbSet<MovimientoStock> MovimientosStock { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallePedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }
            
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(dv => dv.Producto)
                .WithMany(p => p.DetallesVenta)
                .HasForeignKey(dv => dv.ProductoId)
              
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
               
              .HasOne(p => p.Categoria) 
              .WithMany(c => c.Productos) 
              .HasForeignKey(p => p.CategoriaId) 
              .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetallePedido>()
            .HasOne(dp => dp.Pedido)             
            .WithMany(p => p.Detalles)           
            .HasForeignKey(dp => dp.PedidoId)    
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetallePedido>()
          .Property(dp => dp.CantidadKg)
          .HasColumnType("decimal(18,4)"); 
            modelBuilder.Entity<DetallePedido>()
                .Property(dp => dp.PrecioUnitarioKg)
                .HasColumnType("decimal(18,2)"); 
            modelBuilder.Entity<DetallePedido>()
                .Property(dp => dp.Subtotal)
                .HasColumnType("decimal(18,2)"); 
            modelBuilder.Entity<Pedido>()
                .Property(p => p.TotalPedido)
                .HasColumnType("decimal(18,2)");
        }
    }
}
