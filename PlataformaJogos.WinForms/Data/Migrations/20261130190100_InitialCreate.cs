using Microsoft.EntityFrameworkCore.Migrations;

namespace PlataformaJogos.WinForms.Data.Migrations;

/// <summary>Migration inicial fornecida para executar o projeto logo após abrir no Visual Studio.</summary>
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categorias",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Categorias", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                NomeExibicao = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Usuarios", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Jogos",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Titulo = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                Descricao = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                AnoLancamento = table.Column<int>(type: "INTEGER", nullable: true),
                UrlCapa = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                CategoriaId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Jogos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Jogos_Categorias_CategoriaId",
                    column: x => x.CategoriaId,
                    principalTable: "Categorias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "BibliotecaItens",
            columns: table => new
            {
                UsuarioId = table.Column<int>(type: "INTEGER", nullable: false),
                JogoId = table.Column<int>(type: "INTEGER", nullable: false),
                AdicionadoEmUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                UltimoAcessoEmUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BibliotecaItens", x => new { x.UsuarioId, x.JogoId });
                table.ForeignKey(
                    name: "FK_BibliotecaItens_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BibliotecaItens_Jogos_JogoId",
                    column: x => x.JogoId,
                    principalTable: "Jogos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(name: "IX_Categorias_Nome", table: "Categorias", column: "Nome", unique: true);
        migrationBuilder.CreateIndex(name: "IX_Jogos_CategoriaId", table: "Jogos", column: "CategoriaId");
        migrationBuilder.CreateIndex(name: "IX_BibliotecaItens_JogoId", table: "BibliotecaItens", column: "JogoId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "BibliotecaItens");
        migrationBuilder.DropTable(name: "Jogos");
        migrationBuilder.DropTable(name: "Usuarios");
        migrationBuilder.DropTable(name: "Categorias");
    }
}
