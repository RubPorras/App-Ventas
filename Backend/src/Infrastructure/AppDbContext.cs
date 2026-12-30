using GestionNegocio.Domain;
using Microsoft.EntityFrameworkCore;

namespace GestionNegocio.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Cliente>().Property(c => c.Nombre).HasMaxLength(150);
        b.Entity<Cliente>().Property(c => c.Identificacion).HasMaxLength(30);
        b.Entity<Cliente>().HasIndex(c => c.Identificacion).IsUnique();
    }
}