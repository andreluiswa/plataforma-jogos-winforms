using PlataformaJogos.WinForms.Models;

namespace PlataformaJogos.WinForms.Repositories;

// Interfaces definem o que a camada de serviço precisa, sem acoplamento ao EF Core.
public interface IJogoRepository
{
    Task<List<Jogo>> PesquisarAsync(string? titulo, int? categoriaId, bool apenasAtivos);
    Task<Jogo?> ObterAsync(int id);
    Task<bool> ExisteTituloAsync(string titulo, int categoriaId, int? idIgnorado);
    void Adicionar(Jogo jogo);
    Task SalvarAsync();
}

public interface ICategoriaRepository
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> ObterAsync(int id);
    Task<bool> ExisteNomeAsync(string nome);
    void Adicionar(Categoria categoria);
    Task SalvarAsync();
}

public interface IUsuarioRepository
{
    Task<List<Usuario>> ListarAsync();
    Task<Usuario?> ObterAsync(int id);
    void Adicionar(Usuario usuario);
    Task SalvarAsync();
}

public interface IBibliotecaRepository
{
    Task<List<BibliotecaItem>> ListarAsync(int usuarioId);
    Task<BibliotecaItem?> ObterAsync(int usuarioId, int jogoId);
    void Adicionar(BibliotecaItem item);
    void Remover(BibliotecaItem item);
    Task SalvarAsync();
}
