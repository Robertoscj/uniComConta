using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.ContaAPagar;
using uniComConta.Application.DTOs.ContaAPagar;
using uniComConta.Application.Queries.ContaAPagar;
using uniComConta.Domain.Enums;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContasAPagarController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public ContasAPagarController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    /// <summary>
    /// Obtém uma conta a pagar por ID
    /// </summary>
    /// <param name="id">ID da conta a pagar</param>
    /// <returns>Conta a pagar encontrada</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ContaAPagarResponseDto>> GetById(Guid id)
    {
        try
        {
            var query = new GetContaAPagarByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("Conta a pagar não encontrada");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar conta a pagar: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todas as contas a pagar com filtros opcionais
    /// </summary>
    /// <param name="status">Status da conta (opcional)</param>
    /// <param name="fornecedorId">ID do fornecedor (opcional)</param>
    /// <param name="dataInicio">Data de início (opcional)</param>
    /// <param name="dataFim">Data de fim (opcional)</param>
    /// <param name="pageNumber">Número da página</param>
    /// <param name="pageSize">Tamanho da página</param>
    /// <returns>Lista de contas a pagar</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContaAPagarResponseDto>>> GetAll(
        [FromQuery] StatusConta? status = null,
        [FromQuery] Guid? fornecedorId = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var query = new GetAllContasAPagarQuery
            {
                Status = status,
                FornecedorId = fornecedorId,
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
            return BadRequest($"Erro ao buscar contas a pagar: {ex.Message}");
        }
    }

    /// <summary>
    /// Cria uma nova conta a pagar
    /// </summary>
    /// <param name="request">Dados da conta a pagar</param>
    /// <returns>Conta a pagar criada</returns>
    [HttpPost]
    public async Task<ActionResult<ContaAPagarResponseDto>> Create([FromBody] CreateContaAPagarRequestDto request)
    {
        try
        {
            var command = _mapper.Map<CreateContaAPagarCommand>(request);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao criar conta a pagar: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza uma conta a pagar existente
    /// </summary>
    /// <param name="id">ID da conta a pagar</param>
    /// <param name="request">Dados atualizados da conta</param>
    /// <returns>Conta a pagar atualizada</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ContaAPagarResponseDto>> Update(Guid id, [FromBody] UpdateContaAPagarRequestDto request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = _mapper.Map<UpdateContaAPagarCommand>(request);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao atualizar conta a pagar: {ex.Message}");
        }
    }

    /// <summary>
    /// Exclui uma conta a pagar
    /// </summary>
    /// <param name="id">ID da conta a pagar</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            var command = new DeleteContaAPagarCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Conta a pagar não encontrada");

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao excluir conta a pagar: {ex.Message}");
        }
    }

    /// <summary>
    /// Marca uma conta como paga
    /// </summary>
    /// <param name="id">ID da conta a pagar</param>
    /// <param name="request">Dados do pagamento</param>
    /// <returns>Conta a pagar atualizada</returns>
    [HttpPatch("{id}/marcar-como-pago")]
    public async Task<ActionResult<ContaAPagarResponseDto>> MarcarComoPago(Guid id, [FromBody] MarcarComoPagoRequestDto request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = _mapper.Map<MarcarComoPagoCommand>(request);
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
            return BadRequest($"Erro ao marcar conta como paga: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contas vencidas
    /// </summary>
    /// <returns>Lista de contas vencidas</returns>
    [HttpGet("vencidas")]
    public async Task<ActionResult<IEnumerable<ContaAPagarResponseDto>>> GetVencidas()
    {
        try
        {
            var query = new GetAllContasAPagarQuery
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
    /// Obtém contas por fornecedor
    /// </summary>
    /// <param name="fornecedorId">ID do fornecedor</param>
    /// <returns>Lista de contas do fornecedor</returns>
    [HttpGet("fornecedor/{fornecedorId}")]
    public async Task<ActionResult<IEnumerable<ContaAPagarResponseDto>>> GetByFornecedor(Guid fornecedorId)
    {
        try
        {
            var query = new GetAllContasAPagarQuery
            {
                FornecedorId = fornecedorId
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contas do fornecedor: {ex.Message}");
        }
    }
} 