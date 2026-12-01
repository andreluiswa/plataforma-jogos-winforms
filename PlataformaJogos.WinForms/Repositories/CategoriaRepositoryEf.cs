using Microsoft.EntityFrameworkCore;
using PlataformaJogos.WinForms.Data;
using PlataformaJogos.WinForms.Models;

namespace PlataformaJogos.WinForms.Repositories;

public sealed class CategoriaRepositoryEf(AppDbContext db) : ICategoriaRepository
{
    public Task<List<Categoria>> ListarAsync() => db.Categorias.AsNoTracking()
        .OrderBy(x => x.Nome).ToListAsync();

    public Task<Categoria?> ObterAsync(int id) => db.Categorias.FindAsync(id).AsTask();

    public Task<bool> ExisteNomeAsync(string nome)
    {
        var chave = nome.Trim().ToLower();
        return db.Categorias.AnyAsync(x => x.Nome.ToLower() == chave);
    }

    public void Adicionar(Categoria categoria) => db.Categorias.Add(categoria);
    public async Task SalvarAsync() => await db.SaveChangesAsync();
}
