using Microsoft.EntityFrameworkCore;
using PlataformaJogos.WinForms.Models;

namespace PlataformaJogos.WinForms.Data;

/// <summary>Contexto de persistência; cada requisição de serviço usa um escopo próprio.</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Jogo> Jogos => Set<Jogo>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<BibliotecaItem> BibliotecaItens => Set<BibliotecaItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nome).IsRequired().HasMaxLength(80);
            entity.HasIndex(x => x.Nome).IsUnique();
        });

        modelBuilder.Entity<Jogo>(entity =>
        {
            entity.ToTable("Jogos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Titulo).IsRequired().HasMaxLength(150);
            entity.Property(x => x.Descricao).IsRequired().HasMaxLength(2000);
            entity.Property(x => x.UrlCapa).HasMaxLength(500);
            entity.HasOne(x => x.Categoria)
                .WithMany(x => x.Jogos)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.CategoriaId);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.NomeExibicao).IsRequired().HasMaxLength(80);
        });

        modelBuilder.Entity<BibliotecaItem>(entity =>
        {
            entity.ToTable("BibliotecaItens");
            // Impede duplicar a combinação usuário + jogo.
            entity.HasKey(x => new { x.UsuarioId, x.JogoId });
            entity.HasOne(x => x.Usuario)
                .WithMany(x => x.BibliotecaItens)
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Jogo)
                .WithMany(x => x.BibliotecaItens)
                .HasForeignKey(x => x.JogoId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.JogoId);
        });
    }
}
