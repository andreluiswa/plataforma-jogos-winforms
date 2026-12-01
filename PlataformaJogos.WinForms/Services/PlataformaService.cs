using PlataformaJogos.WinForms.DTOs;
using PlataformaJogos.WinForms.Models;
using PlataformaJogos.WinForms.Repositories;

namespace PlataformaJogos.WinForms.Services;

/// <summary>
/// Camada de negócio. A apresentação não conhece o EF Core, e o Repository não decide regras.
/// </summary>
public sealed class PlataformaService(
    IJogoRepository jogos,
    ICategoriaRepository categorias,
    IUsuarioRepository usuarios,
    IBibliotecaRepository biblioteca) : IPlataformaService
{
    public async Task<List<CategoriaDto>> ListarCategoriasAsync() =>
        (await categorias.ListarAsync())
            .Select(x => new CategoriaDto(x.Id, x.Nome)).ToList();

    public async Task<CategoriaDto> CriarCategoriaAsync(string nome)
    {
        nome = nome.Trim();
        if (nome.Length is < 2 or > 80)
            throw new RegraDeNegocioException("A categoria precisa ter entre 2 e 80 caracteres.");
        if (await categorias.ExisteNomeAsync(nome))
            throw new RegraDeNegocioException("Essa categoria já existe.");
        var categoria = new Categoria { Nome = nome };
        categorias.Adicionar(categoria);
        await categorias.SalvarAsync();
        return new CategoriaDto(categoria.Id, categoria.Nome);
    }

    public async Task<List<UsuarioDto>> ListarUsuariosAsync() =>
        (await usuarios.ListarAsync())
            .Select(x => new UsuarioDto(x.Id, x.NomeExibicao)).ToList();

    public async Task<UsuarioDto> CriarUsuarioAsync(string nomeExibicao)
    {
        nomeExibicao = nomeExibicao.Trim();
        if (nomeExibicao.Length is < 2 or > 80)
            throw new RegraDeNegocioException("Informe um nome de usuário com 2 a 80 caracteres.");
        var usuario = new Usuario { NomeExibicao = nomeExibicao };
        usuarios.Adicionar(usuario);
        await usuarios.SalvarAsync();
        return new UsuarioDto(usuario.Id, usuario.NomeExibicao);
    }

    public async Task<List<JogoResumoDto>> PesquisarJogosAsync(
        string? texto, int? categoriaId, bool apenasAtivos = true) =>
        (await jogos.PesquisarAsync(texto, categoriaId, apenasAtivos))
            .Select(x => new JogoResumoDto(
                x.Id, x.Titulo, x.Categoria.Nome, x.AnoLancamento, x.Ativo)).ToList();

    public async Task<JogoDetalheDto?> ObterJogoAsync(int jogoId)
    {
        var jogo = await jogos.ObterAsync(jogoId);
        return jogo is null ? null : Converter(jogo);
    }

    public async Task<JogoDetalheDto> SalvarJogoAsync(JogoEntradaDto entrada, int? jogoId = null)
    {
        var titulo = entrada.Titulo.Trim();
        var descricao = entrada.Descricao.Trim();
        var capa = string.IsNullOrWhiteSpace(entrada.UrlCapa) ? null : entrada.UrlCapa.Trim();

        if (titulo.Length is < 2 or > 150)
            throw new RegraDeNegocioException("O título deve conter entre 2 e 150 caracteres.");
        if (descricao.Length > 2000)
            throw new RegraDeNegocioException("A descrição não pode ultrapassar 2.000 caracteres.");
        if (capa?.Length > 500)
            throw new RegraDeNegocioException("O endereço da capa deve ter até 500 caracteres.");
        if (entrada.AnoLancamento is int ano && (ano < 1970 || ano > 2100))
            throw new RegraDeNegocioException("O ano deve ficar entre 1970 e 2100.");
        var categoriaSelecionada = await categorias.ObterAsync(entrada.CategoriaId)
            ?? throw new RegraDeNegocioException("Selecione uma categoria válida.");
        if (await jogos.ExisteTituloAsync(titulo, entrada.CategoriaId, jogoId))
            throw new RegraDeNegocioException("Já existe um jogo com esse título nessa categoria.");

        Jogo jogo;
        if (jogoId.HasValue)
        {
            jogo = await jogos.ObterAsync(jogoId.Value)
                ?? throw new RegraDeNegocioException("O jogo não foi encontrado.");
        }
        else
        {
            jogo = new Jogo();
            jogos.Adicionar(jogo);
        }

        jogo.Titulo = titulo;
        jogo.Descricao = descricao;
        jogo.AnoLancamento = entrada.AnoLancamento;
        jogo.UrlCapa = capa;
        jogo.Ativo = entrada.Ativo;
        jogo.CategoriaId = entrada.CategoriaId;

        await jogos.SalvarAsync();
        return new JogoDetalheDto(
            jogo.Id, jogo.Titulo, jogo.Descricao, jogo.AnoLancamento,
            jogo.UrlCapa, jogo.Ativo, jogo.CategoriaId, categoriaSelecionada.Nome);
    }

    public async Task DesativarJogoAsync(int jogoId)
    {
        var jogo = await jogos.ObterAsync(jogoId)
            ?? throw new RegraDeNegocioException("O jogo não foi encontrado.");
        jogo.Ativo = false;
        await jogos.SalvarAsync();
    }

    public async Task<List<BibliotecaDto>> ListarBibliotecaAsync(int usuarioId)
    {
        if (await usuarios.ObterAsync(usuarioId) is null)
            throw new RegraDeNegocioException("Selecione um usuário válido.");
        return (await biblioteca.ListarAsync(usuarioId))
            .Select(x => new BibliotecaDto(
                x.JogoId, x.Jogo.Titulo, x.Jogo.Categoria.Nome,
                x.AdicionadoEmUtc, x.UltimoAcessoEmUtc))
            .ToList();
    }

    public async Task AdicionarNaBibliotecaAsync(int usuarioId, int jogoId)
    {
        if (await usuarios.ObterAsync(usuarioId) is null)
            throw new RegraDeNegocioException("O usuário não existe.");
        var jogo = await jogos.ObterAsync(jogoId)
            ?? throw new RegraDeNegocioException("O jogo não existe.");
        if (!jogo.Ativo)
            throw new RegraDeNegocioException("Não é possível adicionar um jogo inativo.");
        if (await biblioteca.ObterAsync(usuarioId, jogoId) is not null)
            throw new RegraDeNegocioException("Esse jogo já está na biblioteca do usuário.");
        biblioteca.Adicionar(new BibliotecaItem
        {
            UsuarioId = usuarioId,
            JogoId = jogoId,
            AdicionadoEmUtc = DateTime.UtcNow
        });
        await biblioteca.SalvarAsync();
    }

    public async Task RemoverDaBibliotecaAsync(int usuarioId, int jogoId)
    {
        var item = await biblioteca.ObterAsync(usuarioId, jogoId)
            ?? throw new RegraDeNegocioException("Esse jogo não está na biblioteca.");
        biblioteca.Remover(item);
        await biblioteca.SalvarAsync();
    }

    public async Task<string> ExecutarSimuladoAsync(int usuarioId, int jogoId)
    {
        var item = await biblioteca.ObterAsync(usuarioId, jogoId)
            ?? throw new RegraDeNegocioException("Adicione o jogo à biblioteca antes de jogar.");
        if (!item.Jogo.Ativo)
            throw new RegraDeNegocioException("Esse jogo está desativado no catálogo.");
        item.UltimoAcessoEmUtc = DateTime.UtcNow;
        await biblioteca.SalvarAsync();
        return $"Execução simulada de '{item.Jogo.Titulo}' realizada. Nenhum jogo externo foi aberto.";
    }

    private static JogoDetalheDto Converter(Jogo j) =>
        new(j.Id, j.Titulo, j.Descricao, j.AnoLancamento,
            j.UrlCapa, j.Ativo, j.CategoriaId, j.Categoria.Nome);
}
