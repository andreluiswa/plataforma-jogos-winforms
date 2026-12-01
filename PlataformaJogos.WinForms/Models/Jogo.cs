namespace PlataformaJogos.WinForms.Models;

/// <summary>Jogo oferecido no catálogo da plataforma.</summary>
public class Jogo
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public int? AnoLancamento { get; set; }
    public string? UrlCapa { get; set; }
    public bool Ativo { get; set; } = true;

    // Relação 1:N: a FK fica no lado muitos (Jogo).
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    // Relação N:M: usuários e jogos associam-se por BibliotecaItem.
    public ICollection<BibliotecaItem> BibliotecaItens { get; set; } = new List<BibliotecaItem>();
}
