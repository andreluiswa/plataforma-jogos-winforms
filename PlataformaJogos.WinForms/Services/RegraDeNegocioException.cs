namespace PlataformaJogos.WinForms.Services;

/// <summary>Erro previsível de regra de negócio para mostrar ao usuário.</summary>
public sealed class RegraDeNegocioException(string mensagem) : Exception(mensagem);
