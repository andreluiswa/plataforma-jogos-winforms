namespace PlataformaJogos.WinForms.Models;

/// <summary>Associação entre usuário e jogo. PK composta: (UsuarioId, JogoId).</summary>
public class BibliotecaItem
{
    public int UsuarioId { get; set; }
    public int JogoId { get; set; }
    public DateTime AdicionadoEmUtc { get; set; }
    public DateTime? UltimoAcessoEmUtc { get; set; }

    public Usuario Usuario { get; set; } = null!;
    public Jogo Jogo { get; set; } = null!;
}
