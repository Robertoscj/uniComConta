using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.Venda;
using uniComConta.Application.DTOs.Venda;
using uniComConta.Application.DTOs.Relatorios;
using uniComConta.Application.Queries.Venda;
using uniComConta.Application.Queries.Relatorios;
using uniComConta.Domain.Enums;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VendasController : ControllerBase
{
    private readonly IMediator _mediator;

    public VendasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém uma venda por ID
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <returns>Venda encontrada</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<VendaResponseDto>> GetById(Guid id)
    {
        try
        {
            var query = new GetVendaByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("Venda não encontrada");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar venda: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todas as vendas com filtros opcionais
    /// </summary>
    /// <param name="status">Status da venda (opcional)</param>
    /// <param name="clienteId">ID do cliente (opcional)</param>
    /// <param name="dataInicio">Data de início (opcional)</param>
    /// <param name="dataFim">Data de fim (opcional)</param>
    /// <param name="pageNumber">Número da página</param>
    /// <param name="pageSize">Tamanho da página</param>
    /// <returns>Lista de vendas</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VendaResponseDto>>> GetAll(
        [FromQuery] StatusVenda? status = null,
        [FromQuery] Guid? clienteId = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var query = new GetAllVendasQuery(pageNumber, pageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar vendas: {ex.Message}");
        }
    }

    /// <summary>
    /// Cria uma nova venda
    /// </summary>
    /// <param name="request">Dados da venda</param>
    /// <returns>Venda criada</returns>
    [HttpPost]
    public async Task<ActionResult<VendaResponseDto>> Create([FromBody] CreateVendaRequestDto request)
    {
        try
        {
            var command = new CreateVendaCommand(request);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao criar venda: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza uma venda existente
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <param name="request">Dados atualizados da venda</param>
    /// <returns>Venda atualizada</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<VendaResponseDto>> Update(Guid id, [FromBody] UpdateVendaRequestDto request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new UpdateVendaCommand(request);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao atualizar venda: {ex.Message}");
        }
    }

    /// <summary>
    /// Exclui uma venda
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            var command = new DeleteVendaCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Venda não encontrada");

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao excluir venda: {ex.Message}");
        }
    }

    /// <summary>
    /// Aprova uma venda
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <param name="request">Dados da aprovação</param>
    /// <returns>Venda aprovada</returns>
    [HttpPatch("{id}/aprovar")]
    public async Task<ActionResult<VendaResponseDto>> Aprovar(Guid id, [FromBody] AprovarVendaRequestDto request)
    {
        try
        {
            if (id != request.VendaId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new AprovarVendaCommand(request);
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
            return BadRequest($"Erro ao aprovar venda: {ex.Message}");
        }
    }

    /// <summary>
    /// Fatura uma venda
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <param name="request">Dados do faturamento</param>
    /// <returns>Venda faturada</returns>
    [HttpPatch("{id}/faturar")]
    public async Task<ActionResult<VendaResponseDto>> Faturar(Guid id, [FromBody] FaturarVendaRequestDto request)
    {
        try
        {
            if (id != request.VendaId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new FaturarVendaCommand(request);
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
            return BadRequest($"Erro ao faturar venda: {ex.Message}");
        }
    }

    /// <summary>
    /// Marca uma venda como entregue
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <param name="request">Dados da entrega</param>
    /// <returns>Venda marcada como entregue</returns>
    [HttpPatch("{id}/marcar-como-entregue")]
    public async Task<ActionResult<VendaResponseDto>> MarcarComoEntregue(Guid id, [FromBody] MarcarComoEntregueRequestDto request)
    {
        try
        {
            if (id != request.VendaId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new MarcarComoEntregueCommand(request);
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
            return BadRequest($"Erro ao marcar venda como entregue: {ex.Message}");
        }
    }

    /// <summary>
    /// Cancela uma venda
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <param name="request">Dados do cancelamento</param>
    /// <returns>Venda cancelada</returns>
    [HttpPatch("{id}/cancelar")]
    public async Task<ActionResult<VendaResponseDto>> Cancelar(Guid id, [FromBody] CancelarVendaRequestDto request)
    {
        try
        {
            if (id != request.VendaId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new CancelarVendaCommand(request);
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
            return BadRequest($"Erro ao cancelar venda: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém orçamentos (vendas com status de orçamento)
    /// </summary>
    /// <returns>Lista de orçamentos</returns>
    [HttpGet("orcamentos")]
    public async Task<ActionResult<IEnumerable<VendaResponseDto>>> GetOrcamentos()
    {
        try
        {
            var query = new GetOrcamentosQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar orçamentos: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém vendas por cliente
    /// </summary>
    /// <param name="clienteId">ID do cliente</param>
    /// <returns>Lista de vendas do cliente</returns>
    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<IEnumerable<VendaResponseDto>>> GetByCliente(Guid clienteId)
    {
        try
        {
            var query = new GetVendasByClienteQuery(clienteId);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar vendas do cliente: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém vendas por status
    /// </summary>
    /// <param name="status">Status da venda</param>
    /// <returns>Lista de vendas com o status especificado</returns>
    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<VendaResponseDto>>> GetByStatus(StatusVenda status)
    {
        try
        {
            var query = new GetVendasByStatusQuery(status);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar vendas por status: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém relatório de vendas por período
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Relatório de vendas</returns>
    [HttpGet("relatorio")]
    public async Task<ActionResult<RelatorioVendasResponseDto>> GetRelatorio(
        [FromQuery] DateTime dataInicio, 
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var query = new GetRelatorioVendasQuery(dataInicio, dataFim);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao gerar relatório de vendas: {ex.Message}");
        }
    }
} 