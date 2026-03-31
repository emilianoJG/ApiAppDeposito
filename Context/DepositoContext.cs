using ApiAppDeposito.Features.Login.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAppDeposito.Context
{
    public class DepositoContext : DbContext
    {

        public DepositoContext(DbContextOptions<DepositoContext> options) : base(options)
        {
            this.Database.SetCommandTimeout(600);
        }

        public virtual DbSet<Usuario> UsuariosDeposito { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.Id);
            });
        }

    }
}
