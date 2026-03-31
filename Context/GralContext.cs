using ApiAppDeposito.Features.Login.Models;
using ApiAppDeposito.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAppDeposito.Context
{
    public class GralContext : DbContext
    {
        public GralContext(DbContextOptions<GralContext> options) : base(options)
        {
            this.Database.SetCommandTimeout(600);
        }
        public virtual DbSet<Usuario> UserRemitos { get; set; }
        public virtual DbSet<Bulto> Bultos { get; set; }
        public virtual DbSet<Productos> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.Id);
            });
            modelBuilder.Entity<Bulto>(entity =>
            {
                entity.HasKey(e => e.Id);
            });
            modelBuilder.Entity<Productos>(entity =>
            {
                entity.HasKey(e => e.Id);
            });
        }
    }
}
