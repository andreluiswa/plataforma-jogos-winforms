using Microsoft.EntityFrameworkCore;
using PlataformaJogos.WinForms.Data;
using PlataformaJogos.WinForms.Models;

namespace PlataformaJogos.WinForms.Repositories;

public sealed class BibliotecaRepositoryEf(AppDbContext db) : IBibliotecaRepository
{
    public Task<List<BibliotecaItem>> ListarAsync(int usuarioId) => db.BibliotecaItens
        .AsNoTracking()
        .Include(x => x.Jogo).ThenInclude(x => x.Categoria)
        .Where(x => x.UsuarioId == usuarioId)
        .OrderByDescending(x => x.AdicionadoEmUtc)
        .ToListAsync();

    public Task<BibliotecaItem?> ObterAsync(int usuarioId, int jogoId) => db.BibliotecaItens
        .Include(x => x.Jogo)
        .FirstOrDefaultAsync(x => x.UsuarioId == usuarioId && x.JogoId == jogoId);

    public void Adicionar(BibliotecaItem item) => db.BibliotecaItens.Add(item);
    public void Remover(BibliotecaItem item) => db.BibliotecaItens.Remove(item);
    public async Task SalvarAsync() => await db.SaveChangesAsync();
}
