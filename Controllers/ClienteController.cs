using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.Cliente;
using uniComConta.Application.DTOs.Cliente;
using uniComConta.Application.Queries.Cliente;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClienteController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClienteController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Buscar cliente por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ClienteResponseDto>> GetById(Guid id)
    {
        var cliente = await _mediator.Send(new GetClienteByIdQuery(id));
        
        if (cliente == null)
        {
            return NotFound("Cliente não encontrado");
        }

        return Ok(cliente);
    }

    /// <summary>
    /// Listar todos os clientes
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteResponseDto>>> GetAll([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 10)
    {
        var clientes = await _mediator.Send(new GetAllClientesQuery(pagina, tamanhoPagina));
        return Ok(clientes);
    }

    /// <summary>
    /// Criar novo cliente
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> Create([FromBody] CreateClienteRequestDto request)
    {
        try
        {
            var command = new CreateClienteCommand(request);
            var cliente = await _mediator.Send(command);
            
            return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Atualizar cliente existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ClienteResponseDto>> Update(Guid id, [FromBody] UpdateClienteRequestDto request)
    {
        try
        {
            request.Id = id;
            var command = new UpdateClienteCommand(request);
            var cliente = await _mediator.Send(command);
            
            return Ok(cliente);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Excluir cliente
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteClienteCommand(id));
        
        if (!result)
        {
            return NotFound("Cliente não encontrado");
        }

        return NoContent();
    }
} 