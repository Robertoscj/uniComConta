using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.ProdutoServico;
using uniComConta.Application.DTOs.ProdutoServico;
using uniComConta.Application.Queries.ProdutoServico;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProdutoServicoController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProdutoServicoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Buscar produto/serviço por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProdutoServicoResponseDto>> GetById(Guid id)
    {
        var produto = await _mediator.Send(new GetProdutoServicoByIdQuery(id));
        
        if (produto == null)
        {
            return NotFound("Produto/Serviço não encontrado");
        }

        return Ok(produto);
    }

    /// <summary>
    /// Listar todos os produtos/serviços
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoServicoResponseDto>>> GetAll(
        [FromQuery] int pagina = 1, 
        [FromQuery] int tamanhoPagina = 10,
        [FromQuery] string? categoria = null)
    {
        var produtos = await _mediator.Send(new GetAllProdutosServicosQuery(pagina, tamanhoPagina, categoria));
        return Ok(produtos);
    }

    /// <summary>
    /// Criar novo produto/serviço
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ProdutoServicoResponseDto>> Create([FromBody] CreateProdutoServicoRequestDto request)
    {
        try
        {
            var command = new CreateProdutoServicoCommand(request);
            var produto = await _mediator.Send(command);
            
            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Atualizar produto/serviço existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ProdutoServicoResponseDto>> Update(Guid id, [FromBody] UpdateProdutoServicoRequestDto request)
    {
        try
        {
            request.Id = id;
            var command = new UpdateProdutoServicoCommand(request);
            var produto = await _mediator.Send(command);
            
            return Ok(produto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Excluir produto/serviço
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteProdutoServicoCommand(id));
        
        if (!result)
        {
            return NotFound("Produto/Serviço não encontrado");
        }

        return NoContent();
    }
} 