using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace PlataformaJogos.WinForms.Data.Migrations;

[DbContext(typeof(AppDbContext))]
public sealed class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.14");

        modelBuilder.Entity("PlataformaJogos.WinForms.Models.Categoria", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Nome").IsRequired().HasMaxLength(80).HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("Nome").IsUnique();
            b.ToTable("Categorias");
        });

        modelBuilder.Entity("PlataformaJogos.WinForms.Models.Usuario", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("NomeExibicao").IsRequired().HasMaxLength(80).HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Usuarios");
        });

        modelBuilder.Entity("PlataformaJogos.WinForms.Models.Jogo", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Titulo").IsRequired().HasMaxLength(150).HasColumnType("TEXT");
            b.Property<string>("Descricao").IsRequired().HasMaxLength(2000).HasColumnType("TEXT");
            b.Property<int?>("AnoLancamento").HasColumnType("INTEGER");
            b.Property<string>("UrlCapa").HasMaxLength(500).HasColumnType("TEXT");
            b.Property<bool>("Ativo").HasColumnType("INTEGER");
            b.Property<int>("CategoriaId").HasColumnType("INTEGER");
            b.HasKey("Id");
            b.HasIndex("CategoriaId");
            b.ToTable("Jogos");
        });

        modelBuilder.Entity("PlataformaJogos.WinForms.Models.BibliotecaItem", b =>
        {
            b.Property<int>("UsuarioId").HasColumnType("INTEGER");
            b.Property<int>("JogoId").HasColumnType("INTEGER");
            b.Property<DateTime>("AdicionadoEmUtc").HasColumnType("TEXT");
            b.Property<DateTime?>("UltimoAcessoEmUtc").HasColumnType("TEXT");
            b.HasKey("UsuarioId", "JogoId");
            b.HasIndex("JogoId");
            b.ToTable("BibliotecaItens");
        });

        modelBuilder.Entity("PlataformaJogos.WinForms.Models.Jogo", b =>
        {
            b.HasOne("PlataformaJogos.WinForms.Models.Categoria", "Categoria")
                .WithMany("Jogos").HasForeignKey("CategoriaId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Categoria");
        });

        modelBuilder.Entity("PlataformaJogos.WinForms.Models.BibliotecaItem", b =>
        {
            b.HasOne("PlataformaJogos.WinForms.Models.Usuario", "Usuario")
                .WithMany("BibliotecaItens").HasForeignKey("UsuarioId")
                .OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.HasOne("PlataformaJogos.WinForms.Models.Jogo", "Jogo")
                .WithMany("BibliotecaItens").HasForeignKey("JogoId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Usuario");
            b.Navigation("Jogo");
        });

        modelBuilder.Entity("PlataformaJogos.WinForms.Models.Categoria", b => b.Navigation("Jogos"));
        modelBuilder.Entity("PlataformaJogos.WinForms.Models.Usuario", b => b.Navigation("BibliotecaItens"));
        modelBuilder.Entity("PlataformaJogos.WinForms.Models.Jogo", b => b.Navigation("BibliotecaItens"));
    }
}
