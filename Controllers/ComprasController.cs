using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.Compra;
using uniComConta.Application.DTOs.Compra;
using uniComConta.Application.DTOs.Relatorio;
using uniComConta.Application.Queries.Compra;
using uniComConta.Domain.Enums;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ComprasController : ControllerBase
{
    private readonly IMediator _mediator;

    public ComprasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém uma compra por ID
    /// </summary>
    /// <param name="id">ID da compra</param>
    /// <returns>Compra encontrada</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<CompraResponseDto>> GetById(Guid id)
    {
        try
        {
            var query = new GetCompraByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("Compra não encontrada");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar compra: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todas as compras com filtros opcionais
    /// </summary>
    /// <param name="status">Status da compra (opcional)</param>
    /// <param name="fornecedorId">ID do fornecedor (opcional)</param>
    /// <param name="dataInicio">Data de início (opcional)</param>
    /// <param name="dataFim">Data de fim (opcional)</param>
    /// <param name="pageNumber">Número da página</param>
    /// <param name="pageSize">Tamanho da página</param>
    /// <returns>Lista de compras</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CompraResponseDto>>> GetAll(
        [FromQuery] StatusCompra? status = null,
        [FromQuery] Guid? fornecedorId = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var query = new GetAllComprasQuery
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
            return BadRequest($"Erro ao buscar compras: {ex.Message}");
        }
    }

    /// <summary>
    /// Cria uma nova compra
    /// </summary>
    /// <param name="request">Dados da compra</param>
    /// <returns>Compra criada</returns>
    [HttpPost]
    public async Task<ActionResult<CompraResponseDto>> Create([FromBody] CreateCompraRequestDto request)
    {
        try
        {
            var command = new CreateCompraCommand(request);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao criar compra: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza uma compra existente
    /// </summary>
    /// <param name="id">ID da compra</param>
    /// <param name="request">Dados atualizados da compra</param>
    /// <returns>Compra atualizada</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<CompraResponseDto>> Update(Guid id, [FromBody] UpdateCompraRequestDto request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new UpdateCompraCommand(request);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao atualizar compra: {ex.Message}");
        }
    }

    /// <summary>
    /// Exclui uma compra
    /// </summary>
    /// <param name="id">ID da compra</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            var command = new DeleteCompraCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Compra não encontrada");

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao excluir compra: {ex.Message}");
        }
    }

    /// <summary>
    /// Aprova uma compra
    /// </summary>
    /// <param name="id">ID da compra</param>
    /// <param name="request">Dados da aprovação</param>
    /// <returns>Compra aprovada</returns>
    [HttpPatch("{id}/aprovar")]
    public async Task<ActionResult<CompraResponseDto>> Aprovar(Guid id, [FromBody] AprovarCompraRequestDto request)
    {
        try
        {
            if (id != request.CompraId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new AprovarCompraCommand(request);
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
            return BadRequest($"Erro ao aprovar compra: {ex.Message}");
        }
    }

    /// <summary>
    /// Efetua pedido de uma compra
    /// </summary>
    /// <param name="id">ID da compra</param>
    /// <param name="request">Dados do pedido</param>
    /// <returns>Compra com pedido efetuado</returns>
    [HttpPatch("{id}/efetuar-pedido")]
    public async Task<ActionResult<CompraResponseDto>> EfetuarPedido(Guid id, [FromBody] EfetuarPedidoRequestDto request)
    {
        try
        {
            if (id != request.CompraId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new EfetuarPedidoCommand(request);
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
            return BadRequest($"Erro ao efetuar pedido: {ex.Message}");
        }
    }

    /// <summary>
    /// Recebe uma compra
    /// </summary>
    /// <param name="id">ID da compra</param>
    /// <param name="request">Dados do recebimento</param>
    /// <returns>Compra recebida</returns>
    [HttpPatch("{id}/receber")]
    public async Task<ActionResult<CompraResponseDto>> Receber(Guid id, [FromBody] ReceberCompraRequestDto request)
    {
        try
        {
            if (id != request.CompraId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new ReceberCompraCommand(request);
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
            return BadRequest($"Erro ao receber compra: {ex.Message}");
        }
    }

    /// <summary>
    /// Cancela uma compra
    /// </summary>
    /// <param name="id">ID da compra</param>
    /// <param name="request">Dados do cancelamento</param>
    /// <returns>Compra cancelada</returns>
    [HttpPatch("{id}/cancelar")]
    public async Task<ActionResult<CompraResponseDto>> Cancelar(Guid id, [FromBody] CancelarCompraRequestDto request)
    {
        try
        {
            if (id != request.CompraId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new CancelarCompraCommand(request);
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
            return BadRequest($"Erro ao cancelar compra: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém compras por fornecedor
    /// </summary>
    /// <param name="fornecedorId">ID do fornecedor</param>
    /// <returns>Lista de compras do fornecedor</returns>
    [HttpGet("fornecedor/{fornecedorId}")]
    public async Task<ActionResult<IEnumerable<CompraResponseDto>>> GetByFornecedor(Guid fornecedorId)
    {
        try
        {
            var query = new GetComprasPorFornecedorQuery(fornecedorId);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar compras do fornecedor: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém compras por número
    /// </summary>
    /// <param name="numeroCompra">Número da compra</param>
    /// <returns>Lista de compras com o número especificado</returns>
    [HttpGet("numero/{numeroCompra}")]
    public async Task<ActionResult<IEnumerable<CompraResponseDto>>> GetByNumero(string numeroCompra)
    {
        try
        {
            var query = new GetComprasPorNumeroQuery(numeroCompra);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar compras por número: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém compras atrasadas
    /// </summary>
    /// <returns>Lista de compras atrasadas</returns>
    [HttpGet("atrasadas")]
    public async Task<ActionResult<IEnumerable<CompraResponseDto>>> GetAtrasadas()
    {
        try
        {
            var query = new GetComprasAtrasadasQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar compras atrasadas: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém relatório de compras por período
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Relatório de compras</returns>
    [HttpGet("relatorio")]
    public async Task<ActionResult<IEnumerable<RelatorioComprasDto>>> GetRelatorio(
        [FromQuery] DateTime dataInicio, 
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var query = new GetRelatorioComprasQuery(dataInicio, dataFim);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao gerar relatório de compras: {ex.Message}");
        }
    }
} 