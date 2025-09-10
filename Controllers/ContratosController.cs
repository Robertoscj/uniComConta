using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.ContratoRecorrente;
using uniComConta.Application.DTOs.ContratoRecorrente;
using uniComConta.Application.Queries.ContratoRecorrente;
using uniComConta.Application.DTOs.Relatorio;
using uniComConta.Domain.Enums;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContratosController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContratosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém um contrato por ID
    /// </summary>
    /// <param name="id">ID do contrato</param>
    /// <returns>Contrato encontrado</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ContratoRecorrenteResponseDto>> GetById(Guid id)
    {
        try
        {
            var query = new GetContratoRecorrenteByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("Contrato não encontrado");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contrato: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todos os contratos com filtros opcionais
    /// </summary>
    /// <param name="status">Status do contrato (opcional)</param>
    /// <param name="clienteId">ID do cliente (opcional)</param>
    /// <param name="tipoRecorrencia">Tipo de recorrência (opcional)</param>
    /// <param name="dataInicio">Data de início (opcional)</param>
    /// <param name="dataFim">Data de fim (opcional)</param>
    /// <param name="pageNumber">Número da página</param>
    /// <param name="pageSize">Tamanho da página</param>
    /// <returns>Lista de contratos</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContratoRecorrenteResponseDto>>> GetAll(
        [FromQuery] StatusContrato? status = null,
        [FromQuery] Guid? clienteId = null,
        [FromQuery] TipoRecorrencia? tipoRecorrencia = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var query = new GetAllContratosRecorrentesQuery
            {
                Status = status,
                ClienteId = clienteId,
                TipoRecorrencia = tipoRecorrencia,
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
            return BadRequest($"Erro ao buscar contratos: {ex.Message}");
        }
    }

    /// <summary>
    /// Cria um novo contrato
    /// </summary>
    /// <param name="request">Dados do contrato</param>
    /// <returns>Contrato criado</returns>
    [HttpPost]
    public async Task<ActionResult<ContratoRecorrenteResponseDto>> Create([FromBody] CreateContratoRecorrenteRequestDto request)
    {
        try
        {
            var command = new CreateContratoRecorrenteCommand(request);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao criar contrato: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza um contrato existente
    /// </summary>
    /// <param name="id">ID do contrato</param>
    /// <param name="request">Dados atualizados do contrato</param>
    /// <returns>Contrato atualizado</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ContratoRecorrenteResponseDto>> Update(Guid id, [FromBody] UpdateContratoRecorrenteRequestDto request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new UpdateContratoRecorrenteCommand(request);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao atualizar contrato: {ex.Message}");
        }
    }

    /// <summary>
    /// Exclui um contrato
    /// </summary>
    /// <param name="id">ID do contrato</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            var command = new DeleteContratoRecorrenteCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Contrato não encontrado");

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao excluir contrato: {ex.Message}");
        }
    }

    /// <summary>
    /// Ativa um contrato
    /// </summary>
    /// <param name="id">ID do contrato</param>
    /// <param name="request">Dados da ativação</param>
    /// <returns>Contrato ativado</returns>
    [HttpPatch("{id}/ativar")]
    public async Task<ActionResult<ContratoRecorrenteResponseDto>> Ativar(Guid id, [FromBody] AtivarContratoRequestDto request)
    {
        try
        {
            if (id != request.ContratoId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new AtivarContratoCommand(request);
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
            return BadRequest($"Erro ao ativar contrato: {ex.Message}");
        }
    }

    /// <summary>
    /// Suspende um contrato
    /// </summary>
    /// <param name="id">ID do contrato</param>
    /// <param name="request">Dados da suspensão</param>
    /// <returns>Contrato suspenso</returns>
    [HttpPatch("{id}/suspender")]
    public async Task<ActionResult<ContratoRecorrenteResponseDto>> Suspender(Guid id, [FromBody] SuspenderContratoRequestDto request)
    {
        try
        {
            if (id != request.ContratoId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new SuspenderContratoCommand(request);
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
            return BadRequest($"Erro ao suspender contrato: {ex.Message}");
        }
    }

    /// <summary>
    /// Cancela um contrato
    /// </summary>
    /// <param name="id">ID do contrato</param>
    /// <param name="request">Dados do cancelamento</param>
    /// <returns>Contrato cancelado</returns>
    [HttpPatch("{id}/cancelar")]
    public async Task<ActionResult<ContratoRecorrenteResponseDto>> Cancelar(Guid id, [FromBody] CancelarContratoRequestDto request)
    {
        try
        {
            if (id != request.ContratoId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new CancelarContratoCommand(request);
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
            return BadRequest($"Erro ao cancelar contrato: {ex.Message}");
        }
    }

    /// <summary>
    /// Registra uma cobrança para o contrato
    /// </summary>
    /// <param name="id">ID do contrato</param>
    /// <param name="request">Dados da cobrança</param>
    /// <returns>Contrato com cobrança registrada</returns>
    [HttpPost("{id}/registrar-cobranca")]
    public async Task<ActionResult<ContratoRecorrenteResponseDto>> RegistrarCobranca(Guid id, [FromBody] RegistrarCobrancaRequestDto request)
    {
        try
        {
            if (id != request.ContratoId)
                return BadRequest("ID da URL não confere com o ID do corpo da requisição");

            var command = new RegistrarCobrancaCommand(request);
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
            return BadRequest($"Erro ao registrar cobrança: {ex.Message}");
        }
    }

    /// <summary>
    /// Processa vencimentos dos contratos
    /// </summary>
    /// <returns>Número de contratos processados</returns>
    [HttpPost("processar-vencimentos")]
    public async Task<ActionResult<int>> ProcessarVencimentos()
    {
        try
        {
            var command = new ProcessarVencimentosCommand(DateTime.Now);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao processar vencimentos: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contratos ativos
    /// </summary>
    /// <returns>Lista de contratos ativos</returns>
    [HttpGet("ativos")]
    public async Task<ActionResult<IEnumerable<ContratoRecorrenteResponseDto>>> GetAtivos()
    {
        try
        {
            var query = new GetContratosAtivosQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contratos ativos: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contratos vencidos
    /// </summary>
    /// <returns>Lista de contratos vencidos</returns>
    [HttpGet("vencidos")]
    public async Task<ActionResult<IEnumerable<ContratoRecorrenteResponseDto>>> GetVencidos()
    {
        try
        {
            var query = new GetContratosVencidosQuery(DateTime.Now);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contratos vencidos: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contratos para cobrança
    /// </summary>
    /// <returns>Lista de contratos para cobrança</returns>
    [HttpGet("para-cobranca")]
    public async Task<ActionResult<IEnumerable<ContratoRecorrenteResponseDto>>> GetParaCobranca()
    {
        try
        {
            var query = new GetContratosParaCobrancaQuery(DateTime.Now.AddDays(7));
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contratos para cobrança: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contratos por cliente
    /// </summary>
    /// <param name="clienteId">ID do cliente</param>
    /// <param name="status">Status do contrato (opcional)</param>
    /// <returns>Lista de contratos do cliente</returns>
    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<IEnumerable<ContratoRecorrenteResponseDto>>> GetByCliente(Guid clienteId, [FromQuery] StatusContrato? status = null)
    {
        try
        {
            var query = new GetContratosPorClienteQuery(clienteId, status);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contratos do cliente: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contratos por número
    /// </summary>
    /// <param name="numeroContrato">Número do contrato</param>
    /// <returns>Lista de contratos com o número especificado</returns>
    [HttpGet("numero/{numeroContrato}")]
    public async Task<ActionResult<IEnumerable<ContratoRecorrenteResponseDto>>> GetByNumero(string numeroContrato)
    {
        try
        {
            var query = new GetContratosPorNumeroQuery(numeroContrato);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contratos por número: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contratos por tipo de recorrência
    /// </summary>
    /// <param name="tipoRecorrencia">Tipo de recorrência</param>
    /// <returns>Lista de contratos do tipo especificado</returns>
    [HttpGet("tipo/{tipoRecorrencia}")]
    public async Task<ActionResult<IEnumerable<ContratoRecorrenteResponseDto>>> GetByTipo(TipoRecorrencia tipoRecorrencia)
    {
        try
        {
            var query = new GetContratosPorTipoQuery(tipoRecorrencia);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar contratos por tipo: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém receita mensal recorrente
    /// </summary>
    /// <returns>Valor da receita mensal recorrente</returns>
    [HttpGet("receita-mensal")]
    public async Task<ActionResult<decimal>> GetReceitaMensal()
    {
        try
        {
            var query = new GetReceitaRecorrenteMensalQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao calcular receita mensal: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém relatório de contratos por período
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Relatório de contratos</returns>
    [HttpGet("relatorio")]
    public async Task<ActionResult<IEnumerable<RelatorioContratosDto>>> GetRelatorio(
        [FromQuery] DateTime dataInicio, 
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var query = new GetRelatorioContratosQuery(dataInicio, dataFim);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao gerar relatório de contratos: {ex.Message}");
        }
    }
} 