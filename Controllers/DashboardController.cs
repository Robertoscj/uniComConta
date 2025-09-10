using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.DTOs.Dashboard;
using uniComConta.Application.Queries.Dashboard;
using uniComConta.Application.Services;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IGerenciadorContasService _gerenciadorContasService;

    public DashboardController(IMediator mediator, IGerenciadorContasService gerenciadorContasService)
    {
        _mediator = mediator;
        _gerenciadorContasService = gerenciadorContasService;
    }

    /// <summary>
    /// Obtém dados agregados do dashboard financeiro
    /// </summary>
    /// <param name="dataInicio">Data de início para filtro (opcional)</param>
    /// <param name="dataFim">Data de fim para filtro (opcional)</param>
    /// <returns>Dados do dashboard financeiro</returns>
    [HttpGet]
    public async Task<ActionResult<DashboardFinanceiroResponseDto>> GetDashboardFinanceiro(
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null)
    {
        try
        {
            var query = new GetDashboardFinanceiroQuery(dataInicio, dataFim);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao obter dados do dashboard: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém resumo financeiro por período
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Resumo financeiro do período</returns>
    [HttpGet("resumo-periodo")]
    public async Task<ActionResult<Dictionary<string, decimal>>> GetResumoFinanceiroPorPeriodo(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var result = await _gerenciadorContasService.ObterResumoFinanceiroPorPeriodoAsync(dataInicio, dataFim);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao obter resumo financeiro: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém contas vencendo nos próximos dias
    /// </summary>
    /// <param name="diasAntecipacao">Número de dias para antecipação (padrão: 5)</param>
    /// <returns>Lista de contas vencendo</returns>
    [HttpGet("contas-vencendo")]
    public async Task<ActionResult<List<ContaVencendoDto>>> GetContasVencendo(
        [FromQuery] int diasAntecipacao = 5)
    {
        try
        {
            var result = await _gerenciadorContasService.ObterContasVencendoAsync(diasAntecipacao);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao obter contas vencendo: {ex.Message}");
        }
    }

    /// <summary>
    /// Calcula o fluxo de caixa para um período
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Valor do fluxo de caixa</returns>
    [HttpGet("fluxo-caixa")]
    public async Task<ActionResult<decimal>> GetFluxoCaixa(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var result = await _gerenciadorContasService.CalcularFluxoCaixaAsync(dataInicio, dataFim);
            return Ok(new { FluxoCaixa = result, DataInicio = dataInicio, DataFim = dataFim });
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao calcular fluxo de caixa: {ex.Message}");
        }
    }

    /// <summary>
    /// Calcula o saldo projetado
    /// </summary>
    /// <returns>Valor do saldo projetado</returns>
    [HttpGet("saldo-projetado")]
    public async Task<ActionResult<decimal>> GetSaldoProjetado()
    {
        try
        {
            var result = await _gerenciadorContasService.CalcularSaldoProjetadoAsync();
            return Ok(new { SaldoProjetado = result, DataCalculo = DateTime.UtcNow });
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao calcular saldo projetado: {ex.Message}");
        }
    }

    /// <summary>
    /// Gera relatório de fluxo de caixa
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Relatório detalhado de fluxo de caixa</returns>
    [HttpGet("relatorio-fluxo-caixa")]
    public async Task<ActionResult<RelatorioFluxoCaixaDto>> GetRelatorioFluxoCaixa(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim)
    {
        try
        {
            var result = await _gerenciadorContasService.GerarRelatorioFluxoCaixaAsync(dataInicio, dataFim);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao gerar relatório de fluxo de caixa: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza status de contas vencidas
    /// </summary>
    /// <returns>Número de contas atualizadas</returns>
    [HttpPost("atualizar-status-vencidos")]
    public async Task<ActionResult<int>> AtualizarStatusVencidos()
    {
        try
        {
            var result = await _gerenciadorContasService.AtualizarStatusVencidosAsync();
            return Ok(new { ContasAtualizadas = result, DataAtualizacao = DateTime.UtcNow });
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao atualizar status vencidos: {ex.Message}");
        }
    }

    /// <summary>
    /// Valida integridade financeira
    /// </summary>
    /// <returns>Resultado da validação</returns>
    [HttpGet("validar-integridade")]
    public async Task<ActionResult<bool>> ValidarIntegridade()
    {
        try
        {
            var result = await _gerenciadorContasService.ValidarIntegridadeFinanceiraAsync();
            return Ok(new { IntegridadeOk = result, DataValidacao = DateTime.UtcNow });
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao validar integridade: {ex.Message}");
        }
    }

    /// <summary>
    /// Processa pagamentos em lote
    /// </summary>
    /// <param name="contasPagarIds">Lista de IDs das contas a pagar</param>
    /// <param name="dataPagamento">Data do pagamento</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("processar-pagamentos-lote")]
    public async Task<ActionResult<bool>> ProcessarPagamentosEmLote(
        [FromBody] List<Guid> contasPagarIds,
        [FromQuery] DateTime dataPagamento)
    {
        try
        {
            var result = await _gerenciadorContasService.ProcessarPagamentosEmLoteAsync(contasPagarIds, dataPagamento);
            return Ok(new { Sucesso = result, ContasProcessadas = contasPagarIds.Count, DataProcessamento = DateTime.UtcNow });
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao processar pagamentos em lote: {ex.Message}");
        }
    }

    /// <summary>
    /// Processa recebimentos em lote
    /// </summary>
    /// <param name="contasReceberIds">Lista de IDs das contas a receber</param>
    /// <param name="dataRecebimento">Data do recebimento</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("processar-recebimentos-lote")]
    public async Task<ActionResult<bool>> ProcessarRecebimentosEmLote(
        [FromBody] List<Guid> contasReceberIds,
        [FromQuery] DateTime dataRecebimento)
    {
        try
        {
            var result = await _gerenciadorContasService.ProcessarRecebimentosEmLoteAsync(contasReceberIds, dataRecebimento);
            return Ok(new { Sucesso = result, ContasProcessadas = contasReceberIds.Count, DataProcessamento = DateTime.UtcNow });
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao processar recebimentos em lote: {ex.Message}");
        }
    }
} 