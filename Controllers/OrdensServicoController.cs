using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.OrdemServico;
using uniComConta.Application.DTOs.OrdemServico;
using uniComConta.Application.Queries.OrdemServico;
using uniComConta.Application.DTOs.Relatorio;
using uniComConta.Domain.Enums;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdensServicoController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdensServicoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém uma ordem de serviço por ID
    /// </summary>
    /// <param name="id">ID da ordem de serviço</param>
    /// <returns>Ordem de serviço encontrada</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<OrdemServicoResponseDto>> GetById(Guid id)
    {
        try
        {
            var query = new GetOrdemServicoByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("Ordem de serviço não encontrada");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar ordem de serviço: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todas as ordens de serviço com filtros opcionais
    /// </summary>
    /// <param name="status">Status da ordem (opcional)</param>
    /// <param name="clienteId">ID do cliente (opcional)</param>
    /// <param name="dataInicio">Data de início (opcional)</param>
    /// <param name="dataFim">Data de fim (opcional)</param>
    /// <param name="pageNumber">Número da página</param>
    /// <param name="pageSize">Tamanho da página</param>
    /// <returns>Lista de ordens de serviço</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponseDto>>> GetAll(
        [FromQuery] StatusOrdemServico? status = null,
        [FromQuery] Guid? clienteId = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var query = new GetAllOrdensServicoQuery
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
            return BadRequest($"Erro ao buscar ordens de serviço: {ex.Message}");
        }
    }

    /// <summary>
    /// Cria uma nova ordem de serviço
    /// </summary>
    /// <param name="request">Dados da ordem de serviço</param>
    /// <returns>Ordem de serviço criada</returns>
    [HttpPost]
    public async Task<ActionResult<OrdemServicoResponseDto>> Create([FromBody] CreateOrdemServicoRequestDto request)
    {
        try
        {
            var command = new CreateOrdemServicoCommand(request);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao criar ordem de serviço: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza uma ordem de serviço existente
    /// </summary>
    /// <param name="id">ID da ordem de serviço</param>
    /// <param name="request">Dados atualizados da ordem</param>
    /// <returns>Ordem de serviço atualizada</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<OrdemServicoResponseDto>> Update(Guid id, [FromBody] UpdateOrdemServicoRequestDto request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new UpdateOrdemServicoCommand(request);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao atualizar ordem de serviço: {ex.Message}");
        }
    }

    /// <summary>
    /// Exclui uma ordem de serviço
    /// </summary>
    /// <param name="id">ID da ordem de serviço</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            var command = new DeleteOrdemServicoCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Ordem de serviço não encontrada");

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao excluir ordem de serviço: {ex.Message}");
        }
    }

    /// <summary>
    /// Inicia uma ordem de serviço
    /// </summary>
    /// <param name="id">ID da ordem de serviço</param>
    /// <param name="request">Dados do início</param>
    /// <returns>Ordem de serviço iniciada</returns>
    [HttpPatch("{id}/iniciar")]
    public async Task<ActionResult<OrdemServicoResponseDto>> Iniciar(Guid id, [FromBody] IniciarServicoRequestDto request)
    {
        try
        {
            if (id != request.OrdemServicoId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new IniciarServicoCommand(request);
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
            return BadRequest($"Erro ao iniciar ordem de serviço: {ex.Message}");
        }
    }

    /// <summary>
    /// Conclui uma ordem de serviço
    /// </summary>
    /// <param name="id">ID da ordem de serviço</param>
    /// <param name="request">Dados da conclusão</param>
    /// <returns>Ordem de serviço concluída</returns>
    [HttpPatch("{id}/concluir")]
    public async Task<ActionResult<OrdemServicoResponseDto>> Concluir(Guid id, [FromBody] ConcluirServicoRequestDto request)
    {
        try
        {
            if (id != request.OrdemServicoId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new ConcluirServicoCommand(request);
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
            return BadRequest($"Erro ao concluir ordem de serviço: {ex.Message}");
        }
    }

    /// <summary>
    /// Cancela uma ordem de serviço
    /// </summary>
    /// <param name="id">ID da ordem de serviço</param>
    /// <param name="request">Dados do cancelamento</param>
    /// <returns>Ordem de serviço cancelada</returns>
    [HttpPatch("{id}/cancelar")]
    public async Task<ActionResult<OrdemServicoResponseDto>> Cancelar(Guid id, [FromBody] CancelarOrdemServicoRequestDto request)
    {
        try
        {
            if (id != request.OrdemServicoId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new CancelarOrdemServicoCommand(request);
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
            return BadRequest($"Erro ao cancelar ordem de serviço: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém ordens de serviço abertas
    /// </summary>
    /// <returns>Lista de ordens abertas</returns>
    [HttpGet("abertas")]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponseDto>>> GetAbertas()
    {
        try
        {
            var query = new GetOrdensAbertasQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar ordens abertas: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém ordens de serviço em andamento
    /// </summary>
    /// <returns>Lista de ordens em andamento</returns>
    [HttpGet("em-andamento")]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponseDto>>> GetEmAndamento()
    {
        try
        {
            var query = new GetOrdensEmAndamentoQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar ordens em andamento: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém ordens de serviço atrasadas
    /// </summary>
    /// <returns>Lista de ordens atrasadas</returns>
    [HttpGet("atrasadas")]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponseDto>>> GetAtrasadas()
    {
        try
        {
            var query = new GetOrdensAtrasadasQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar ordens atrasadas: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém ordens de serviço por cliente
    /// </summary>
    /// <param name="clienteId">ID do cliente</param>
    /// <returns>Lista de ordens do cliente</returns>
    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponseDto>>> GetByCliente(Guid clienteId)
    {
        try
        {
            var query = new GetOrdensPorClienteQuery(clienteId);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar ordens do cliente: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém ordens de serviço por número
    /// </summary>
    /// <param name="numeroOrdem">Número da ordem</param>
    /// <returns>Lista de ordens com o número especificado</returns>
    [HttpGet("numero/{numeroOrdem}")]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponseDto>>> GetByNumero(string numeroOrdem)
    {
        try
        {
            var query = new GetOrdensPorNumeroQuery(numeroOrdem);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar ordens por número: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém ordens de serviço por status
    /// </summary>
    /// <param name="status">Status da ordem</param>
    /// <returns>Lista de ordens com o status especificado</returns>
    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponseDto>>> GetByStatus(StatusOrdemServico status)
    {
        try
        {
            var query = new GetOrdensPorStatusQuery(status);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar ordens por status: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém tempo médio de execução dos serviços
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Tempo médio de execução</returns>
    [HttpGet("tempo-medio-execucao")]
    public async Task<ActionResult<TimeSpan>> GetTempoMedioExecucao(
        [FromQuery] DateTime dataInicio, 
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var query = new GetTempoMedioExecucaoQuery(dataInicio, dataFim);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao calcular tempo médio de execução: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém serviços com maior tempo de execução
    /// </summary>
    /// <param name="limite">Limite de resultados</param>
    /// <returns>Lista de serviços com maior tempo</returns>
    [HttpGet("maior-tempo-execucao")]
    public async Task<ActionResult<IEnumerable<ServicoTempoExecucaoDto>>> GetServicosMaiorTempoExecucao([FromQuery] int limite = 10)
    {
        try
        {
            var query = new GetServicosMaiorTempoExecucaoQuery(limite);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar serviços com maior tempo: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém total de serviços por período
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Total de serviços no período</returns>
    [HttpGet("total-periodo")]
    public async Task<ActionResult<decimal>> GetTotalPorPeriodo(
        [FromQuery] DateTime dataInicio, 
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var query = new GetTotalServicosPorPeriodoQuery(dataInicio, dataFim);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao calcular total por período: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém total de ordens por status
    /// </summary>
    /// <returns>Total por status</returns>
    [HttpGet("total-por-status")]
    public async Task<ActionResult<IEnumerable<TotalPorStatusDto>>> GetTotalPorStatus()
    {
        try
        {
            var query = new GetTotalPorStatusQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar total por status: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém relatório de ordens de serviço por período
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Relatório de ordens de serviço</returns>
    [HttpGet("relatorio")]
    public async Task<ActionResult<IEnumerable<RelatorioOrdensServicoDto>>> GetRelatorio(
        [FromQuery] DateTime dataInicio, 
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var query = new GetRelatorioOrdensServicoQuery(dataInicio, dataFim);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao gerar relatório de ordens de serviço: {ex.Message}");
        }
    }
} 