namespace PlataformaJogos.WinForms.Models;

/// <summary>Usuário de demonstração, sem login/senha nesta versão acadêmica.</summary>
public class Usuario
{
    public int Id { get; set; }
    public string NomeExibicao { get; set; } = string.Empty;
    public ICollection<BibliotecaItem> BibliotecaItens { get; set; } = new List<BibliotecaItem>();
}
