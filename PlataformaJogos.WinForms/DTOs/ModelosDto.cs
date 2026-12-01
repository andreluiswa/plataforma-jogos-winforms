namespace PlataformaJogos.WinForms.DTOs;

// DTOs: os formulários recebem dados projetados, e não entidades rastreadas pelo EF.
public sealed record CategoriaDto(int Id, string Nome);
public sealed record UsuarioDto(int Id, string NomeExibicao);

public sealed record JogoResumoDto(int Id, string Titulo, string Categoria, int? AnoLancamento, bool Ativo)
{
    public string Situacao => Ativo ? "Disponível" : "Inativo";
    public string Ano => AnoLancamento?.ToString() ?? "—";
}

public sealed record JogoDetalheDto(
    int Id,
    string Titulo,
    string Descricao,
    int? AnoLancamento,
    string? UrlCapa,
    bool Ativo,
    int CategoriaId,
    string Categoria);

public sealed record JogoEntradaDto(
    string Titulo,
    string Descricao,
    int? AnoLancamento,
    string? UrlCapa,
    int CategoriaId,
    bool Ativo);

public sealed record BibliotecaDto(
    int JogoId,
    string Titulo,
    string Categoria,
    DateTime AdicionadoEmUtc,
    DateTime? UltimoAcessoEmUtc)
{
    public string AdicionadoEm => AdicionadoEmUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
    public string UltimoAcessoEm => UltimoAcessoEmUtc?.ToLocalTime().ToString("dd/MM/yyyy HH:mm") ?? "Nunca";
}
