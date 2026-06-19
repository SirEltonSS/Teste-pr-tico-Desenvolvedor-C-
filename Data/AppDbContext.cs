using GerenciadorEnderecos.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorEnderecos.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Endereco> Enderecos => Set<Endereco>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasIndex(usuario => usuario.UsuarioLogin).IsUnique();
            entity.Property(usuario => usuario.UsuarioLogin).HasColumnName("Usuario");
        });

        modelBuilder.Entity<Endereco>(entity =>
        {
            entity.ToTable("Enderecos");
            entity.HasOne(endereco => endereco.Usuario)
                .WithMany(usuario => usuario.Enderecos)
                .HasForeignKey(endereco => endereco.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
