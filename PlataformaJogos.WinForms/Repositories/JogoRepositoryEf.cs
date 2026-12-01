using Microsoft.EntityFrameworkCore;
using PlataformaJogos.WinForms.Data;
using PlataformaJogos.WinForms.Models;

namespace PlataformaJogos.WinForms.Repositories;

public sealed class JogoRepositoryEf(AppDbContext db) : IJogoRepository
{
    public async Task<List<Jogo>> PesquisarAsync(string? titulo, int? categoriaId, bool apenasAtivos)
    {
        var query = db.Jogos.AsNoTracking().Include(x => x.Categoria).AsQueryable();
        if (apenasAtivos)
            query = query.Where(x => x.Ativo);
        if (categoriaId.HasValue)
            query = query.Where(x => x.CategoriaId == categoriaId.Value);
        if (!string.IsNullOrWhiteSpace(titulo))
            query = query.Where(x => EF.Functions.Like(x.Titulo, $"%{titulo.Trim()}%"));
        return await query.OrderBy(x => x.Titulo).ToListAsync();
    }

    public Task<Jogo?> ObterAsync(int id) => db.Jogos
        .Include(x => x.Categoria)
        .FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> ExisteTituloAsync(string titulo, int categoriaId, int? idIgnorado)
    {
        var chave = titulo.Trim().ToLower();
        return db.Jogos.AnyAsync(x =>
            x.CategoriaId == categoriaId && x.Titulo.ToLower() == chave &&
            (!idIgnorado.HasValue || x.Id != idIgnorado.Value));
    }

    public void Adicionar(Jogo jogo) => db.Jogos.Add(jogo);
    public async Task SalvarAsync() => await db.SaveChangesAsync();
}
