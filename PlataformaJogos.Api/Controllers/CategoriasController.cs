using Microsoft.AspNetCore.Mvc;
using PlataformaJogos.WinForms.DTOs;
using PlataformaJogos.WinForms.Services;

namespace PlataformaJogos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController(IPlataformaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> Get()
        => Ok(await service.ListarCategoriasAsync());

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Post([FromBody] string nome)
    {
        try
        {
            var criada = await service.CriarCategoriaAsync(nome);
            return Ok(criada);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
