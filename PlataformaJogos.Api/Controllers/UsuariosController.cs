using Microsoft.AspNetCore.Mvc;
using PlataformaJogos.WinForms.DTOs;
using PlataformaJogos.WinForms.Services;

namespace PlataformaJogos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController(IPlataformaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UsuarioDto>>> Get()
        => Ok(await service.ListarUsuariosAsync());

    [HttpPost]
    public async Task<ActionResult<UsuarioDto>> Post([FromBody] string nomeExibicao)
    {
        try
        {
            var criado = await service.CriarUsuarioAsync(nomeExibicao);
            return Ok(criado);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
