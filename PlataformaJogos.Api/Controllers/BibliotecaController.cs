using Microsoft.AspNetCore.Mvc;
using PlataformaJogos.WinForms.DTOs;
using PlataformaJogos.WinForms.Services;

namespace PlataformaJogos.Api.Controllers;

[ApiController]
[Route("api/usuarios/{usuarioId:int}/biblioteca")]
public class BibliotecaController(IPlataformaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BibliotecaDto>>> Listar(int usuarioId)
    {
        var itens = await service.ListarBibliotecaAsync(usuarioId);
        return Ok(itens);
    }

    [HttpPost("{jogoId:int}")]
    public async Task<IActionResult> Adicionar(int usuarioId, int jogoId)
    {
        try
        {
            await service.AdicionarNaBibliotecaAsync(usuarioId, jogoId);
            return Ok(new { mensagem = "Jogo adicionado à biblioteca com sucesso." });
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("{jogoId:int}/jogar")]
    public async Task<IActionResult> Jogar(int usuarioId, int jogoId)
    {
        try
        {
            var resultado = await service.ExecutarSimuladoAsync(usuarioId, jogoId);
            return Ok(new { mensagem = resultado });
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{jogoId:int}")]
    public async Task<IActionResult> Remover(int usuarioId, int jogoId)
    {
        try
        {
            await service.RemoverDaBibliotecaAsync(usuarioId, jogoId);
            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
