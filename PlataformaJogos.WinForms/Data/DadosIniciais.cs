using Microsoft.EntityFrameworkCore;
using PlataformaJogos.WinForms.Models;

namespace PlataformaJogos.WinForms.Data;

public static class DadosIniciais
{
    /// <summary>
    /// Popular somente um banco novo. Após a primeira execução, os cadastros ficam
    /// preservados no SQLite, inclusive entre reinicializações do WinForms.
    /// </summary>
    public static async Task InicializarAsync(AppDbContext db)
    {
        if (!await db.Categorias.AnyAsync())
        {
            db.Categorias.AddRange(
                new Categoria { Nome = "RPG" },
                new Categoria { Nome = "Aventura" },
                new Categoria { Nome = "Corrida" },
                new Categoria { Nome = "Estratégia" },
                new Categoria { Nome = "Simulação" });
            await db.SaveChangesAsync();
        }

        if (!await db.Usuarios.AnyAsync())
        {
            db.Usuarios.AddRange(
                new Usuario { NomeExibicao = "Jogador 1" },
                new Usuario { NomeExibicao = "Jogador 2" });
            await db.SaveChangesAsync();
        }

        if (!await db.Jogos.AnyAsync())
        {
            var categories = await db.Categorias.ToDictionaryAsync(x => x.Nome, x => x.Id);
            db.Jogos.AddRange(
                new Jogo { Titulo = "Crônicas de Valoria", Descricao = "Uma aventura RPG de fantasia em um reino cheio de mistérios.", AnoLancamento = 2025, CategoriaId = categories["RPG"] },
                new Jogo { Titulo = "Nebula Drift", Descricao = "Corrida futurista por pistas espaciais e planetas distantes.", AnoLancamento = 2026, CategoriaId = categories["Corrida"] },
                new Jogo { Titulo = "Vale dos Ventos", Descricao = "Explore um mundo aberto e desvende segredos antigos.", AnoLancamento = 2024, CategoriaId = categories["Aventura"] },
                new Jogo { Titulo = "Império Pixel", Descricao = "Construa cidades e gerencie recursos e estratégias.", AnoLancamento = 2023, CategoriaId = categories["Estratégia"] },
                new Jogo { Titulo = "Estação Aurora", Descricao = "Simulador de gestão de uma estação científica remota.", AnoLancamento = 2025, CategoriaId = categories["Simulação"] });
            await db.SaveChangesAsync();
        }
    }
}
