using PlataformaJogos.WinForms.DTOs;

namespace PlataformaJogos.WinForms.Services;

public interface IPlataformaService
{
    Task<List<CategoriaDto>> ListarCategoriasAsync();
    Task<CategoriaDto> CriarCategoriaAsync(string nome);
    Task<List<UsuarioDto>> ListarUsuariosAsync();
    Task<UsuarioDto> CriarUsuarioAsync(string nomeExibicao);

    Task<List<JogoResumoDto>> PesquisarJogosAsync(string? texto, int? categoriaId, bool apenasAtivos = true);
    Task<JogoDetalheDto?> ObterJogoAsync(int jogoId);
    Task<JogoDetalheDto> SalvarJogoAsync(JogoEntradaDto entrada, int? jogoId = null);
    Task DesativarJogoAsync(int jogoId);

    Task<List<BibliotecaDto>> ListarBibliotecaAsync(int usuarioId);
    Task AdicionarNaBibliotecaAsync(int usuarioId, int jogoId);
    Task RemoverDaBibliotecaAsync(int usuarioId, int jogoId);
    Task<string> ExecutarSimuladoAsync(int usuarioId, int jogoId);
}
