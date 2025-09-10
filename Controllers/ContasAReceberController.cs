using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.ContaAReceber;
using uniComConta.Application.DTOs.ContaAReceber;
using uniComConta.Application.Queries.ContaAReceber;
using uniComConta.Domain.Enums;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContasAReceberController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public ContasAReceberController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    /// <summary>
    /// Obtém uma conta a receber por ID
    /// </summary>
    /// <param name="id">ID da conta a receber</param>
    /// <returns>Conta a receber encontrada</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ContaAReceberResponseDto>> GetById(Guid id)
    {
        try
        {
            var query = new GetContaAReceberByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("Conta a receber não encontrada");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar conta a receber: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todas as contas a receber com filtros opcionais
    /// </summary>
    /// <param name="status">Status da conta (opcional)</param>
    /// <param name="clienteId">ID do cliente (opcional)</param>
    /// <param name="dataInicio">Data de início (opcional)</param>
    /// <param name="dataFim">Data de fim (opcional)</param>
    /// <param name="pageNumber">Número da página</param>
    /// <param name="pageSize">Tamanho da página</param>
    /// <returns>Lista de contas a receber</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContaAReceberResponseDto>>> GetAll(
        [FromQuery] StatusConta? status = null,
        [FromQuery] Guid? clienteId = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var query = new GetAllContasAReceberQuery
            {
                Status = status,
                ClienteId = clienteId,
                DataInicio = dataInicio,
                DataFim = dataFim,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contas a receber: {ex.Message}");
        }
    }

    /// <summary>
    /// Cria uma nova conta a receber
    /// </summary>
    /// <param name="request">Dados da conta a receber</param>
    /// <returns>Conta a receber criada</returns>
    [HttpPost]
    public async Task<ActionResult<ContaAReceberResponseDto>> Create([FromBody] CreateContaAReceberRequestDto request)
    {
        try
        {
            var command = _mapper.Map<CreateContaAReceberCommand>(request);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao criar conta a receber: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza uma conta a receber existente
    /// </summary>
    /// <param name="id">ID da conta a receber</param>
    /// <param name="request">Dados atualizados da conta</param>
    /// <returns>Conta a receber atualizada</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ContaAReceberResponseDto>> Update(Guid id, [FromBody] UpdateContaAReceberRequestDto request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = _mapper.Map<UpdateContaAReceberCommand>(request);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao atualizar conta a receber: {ex.Message}");
        }
    }

    /// <summary>
    /// Exclui uma conta a receber
    /// </summary>
    /// <param name="id">ID da conta a receber</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            var command = new DeleteContaAReceberCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Conta a receber não encontrada");

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao excluir conta a receber: {ex.Message}");
        }
    }

    /// <summary>
    /// Marca uma conta como recebida
    /// </summary>
    /// <param name="id">ID da conta a receber</param>
    /// <param name="request">Dados do recebimento</param>
    /// <returns>Conta a receber atualizada</returns>
    [HttpPatch("{id}/marcar-como-recebido")]
    public async Task<ActionResult<ContaAReceberResponseDto>> MarcarComoRecebido(Guid id, [FromBody] MarcarComoRecebidoRequestDto request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = _mapper.Map<MarcarComoRecebidoCommand>(request);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao marcar conta como recebida: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contas vencidas
    /// </summary>
    /// <returns>Lista de contas vencidas</returns>
    [HttpGet("vencidas")]
    public async Task<ActionResult<IEnumerable<ContaAReceberResponseDto>>> GetVencidas()
    {
        try
        {
            var query = new GetAllContasAReceberQuery
            {
                Status = StatusConta.Vencido
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contas vencidas: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contas por cliente
    /// </summary>
    /// <param name="clienteId">ID do cliente</param>
    /// <returns>Lista de contas do cliente</returns>
    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<IEnumerable<ContaAReceberResponseDto>>> GetByCliente(Guid clienteId)
    {
        try
        {
            var query = new GetAllContasAReceberQuery
            {
                ClienteId = clienteId
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contas do cliente: {ex.Message}");
        }
    }
} 