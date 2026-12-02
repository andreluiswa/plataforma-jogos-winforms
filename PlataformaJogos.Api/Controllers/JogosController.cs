using Microsoft.AspNetCore.Mvc;
using PlataformaJogos.WinForms.DTOs;
using PlataformaJogos.WinForms.Services;

namespace PlataformaJogos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogosController(IPlataformaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<JogoResumoDto>>> Get(
        [FromQuery] string? busca,
        [FromQuery] int? categoriaId,
        [FromQuery] bool apenasAtivos = true)
    {
        var jogos = await service.PesquisarJogosAsync(busca, categoriaId, apenasAtivos);
        return Ok(jogos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<JogoDetalheDto>> GetPorId(int id)
    {
        var jogo = await service.ObterJogoAsync(id);
        if (jogo is null)
            return NotFound(new { mensagem = "Jogo não encontrado." });

        return Ok(jogo);
    }

    [HttpPost]
    public async Task<ActionResult<JogoDetalheDto>> Post([FromBody] JogoEntradaDto entrada)
    {
        try
        {
            var criado = await service.SalvarJogoAsync(entrada, null);
            return CreatedAtAction(nameof(GetPorId), new { id = criado.Id }, criado);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<JogoDetalheDto>> Put(int id, [FromBody] JogoEntradaDto entrada)
    {
        try
        {
            var atualizado = await service.SalvarJogoAsync(entrada, id);
            return Ok(atualizado);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await service.DesativarJogoAsync(id);
            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
