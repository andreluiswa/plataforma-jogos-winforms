using Microsoft.EntityFrameworkCore;
using PlataformaJogos.WinForms.Data;
using PlataformaJogos.WinForms.Models;

namespace PlataformaJogos.WinForms.Repositories;

public sealed class UsuarioRepositoryEf(AppDbContext db) : IUsuarioRepository
{
    public Task<List<Usuario>> ListarAsync() => db.Usuarios.AsNoTracking()
        .OrderBy(x => x.NomeExibicao).ToListAsync();

    public Task<Usuario?> ObterAsync(int id) => db.Usuarios.FindAsync(id).AsTask();

    public void Adicionar(Usuario usuario) => db.Usuarios.Add(usuario);
    public async Task SalvarAsync() => await db.SaveChangesAsync();
}
