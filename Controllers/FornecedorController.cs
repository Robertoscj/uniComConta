using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.Fornecedor;
using uniComConta.Application.DTOs.Fornecedor;
using uniComConta.Application.Queries.Fornecedor;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FornecedorController : ControllerBase
{
    private readonly IMediator _mediator;

    public FornecedorController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Buscar fornecedor por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<FornecedorResponseDto>> GetById(Guid id)
    {
        var fornecedor = await _mediator.Send(new GetFornecedorByIdQuery(id));
        
        if (fornecedor == null)
        {
            return NotFound("Fornecedor não encontrado");
        }

        return Ok(fornecedor);
    }

    /// <summary>
    /// Listar todos os fornecedores
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FornecedorResponseDto>>> GetAll([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 10)
    {
        var fornecedores = await _mediator.Send(new GetAllFornecedoresQuery(pagina, tamanhoPagina));
        return Ok(fornecedores);
    }

    /// <summary>
    /// Criar novo fornecedor
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<FornecedorResponseDto>> Create([FromBody] CreateFornecedorRequestDto request)
    {
        try
        {
            var command = new CreateFornecedorCommand(request);
            var fornecedor = await _mediator.Send(command);
            
            return CreatedAtAction(nameof(GetById), new { id = fornecedor.Id }, fornecedor);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Atualizar fornecedor existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<FornecedorResponseDto>> Update(Guid id, [FromBody] UpdateFornecedorRequestDto request)
    {
        try
        {
            request.Id = id;
            var command = new UpdateFornecedorCommand(request);
            var fornecedor = await _mediator.Send(command);
            
            return Ok(fornecedor);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Excluir fornecedor
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteFornecedorCommand(id));
        
        if (!result)
        {
            return NotFound("Fornecedor não encontrado");
        }

        return NoContent();
    }
} 