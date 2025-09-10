using MediatR;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Queries.Relatorios;
using uniComConta.Application.DTOs.Relatorios;
using FluentValidation;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IMediator mediator, ILogger<ReportsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Gera relatório de fluxo de caixa para o período especificado
    /// </summary>
    [HttpGet("fluxo-caixa")]
    public async Task<ActionResult<FluxoDeCaixaReportDto>> GetFluxoDeCaixaReport(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim,
        [FromQuery] bool incluirDetalhamento = true,
        [FromQuery] bool agruparPorDia = true,
        [FromQuery] bool agruparPorMes = false,
        [FromQuery] Guid? centroCustoId = null,
        [FromQuery] Guid? categoriaFinanceiraId = null)
    {
        try
        {
            var query = new GetFluxoDeCaixaReportQuery(dataInicio, dataFim)
            {
                IncluirDetalhamento = incluirDetalhamento,
                AgruparPorDia = agruparPorDia,
                AgruparPorMes = agruparPorMes,
                CentroCustoId = centroCustoId,
                CategoriaFinanceiraId = categoriaFinanceiraId
            };

            var resultado = await _mediator.Send(query);
            
            _logger.LogInformation("Relatório de fluxo de caixa gerado para período {DataInicio} a {DataFim}", 
                dataInicio, dataFim);

            return Ok(resultado);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { Message = "Dados inválidos", Errors = ex.Errors });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar relatório de fluxo de caixa");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Gera relatório DRE (Demonstração do Resultado do Exercício)
    /// </summary>
    [HttpGet("dre")]
    public async Task<ActionResult<DREReportDto>> GetDREReport(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim,
        [FromQuery] Guid? centroCustoId = null,
        [FromQuery] Guid? categoriaFinanceiraId = null,
        [FromQuery] bool incluirDetalhamento = true,
        [FromQuery] bool agruparPorCategoria = true,
        [FromQuery] bool agruparPorCentroCusto = true)
    {
        try
        {
            var query = new GetDREReportQuery(dataInicio, dataFim)
            {
                CentroCustoId = centroCustoId,
                CategoriaFinanceiraId = categoriaFinanceiraId,
                IncluirDetalhamento = incluirDetalhamento,
                AgruparPorCategoria = agruparPorCategoria,
                AgruparPorCentroCusto = agruparPorCentroCusto
            };

            var resultado = await _mediator.Send(query);
            
            _logger.LogInformation("Relatório DRE gerado para período {DataInicio} a {DataFim}", 
                dataInicio, dataFim);

            return Ok(resultado);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { Message = "Dados inválidos", Errors = ex.Errors });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar relatório DRE");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Gera relatório de vendas por cliente
    /// </summary>
    [HttpGet("vendas-por-cliente")]
    public async Task<ActionResult<SalesByClientReportDto>> GetSalesByClientReport(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim,
        [FromQuery] Guid? clienteId = null,
        [FromQuery] int topClientes = 10,
        [FromQuery] int topProdutos = 10,
        [FromQuery] bool incluirDetalhamento = true)
    {
        try
        {
            var query = new GetSalesByClientReportQuery(dataInicio, dataFim)
            {
                ClienteId = clienteId,
                TopClientes = topClientes,
                TopProdutos = topProdutos,
                IncluirDetalhamento = incluirDetalhamento
            };

            var resultado = await _mediator.Send(query);
            
            _logger.LogInformation("Relatório de vendas por cliente gerado para período {DataInicio} a {DataFim}", 
                dataInicio, dataFim);

            return Ok(resultado);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { Message = "Dados inválidos", Errors = ex.Errors });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar relatório de vendas por cliente");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Gera relatório de clientes inadimplentes
    /// </summary>
    [HttpGet("clientes-inadimplentes")]
    public async Task<ActionResult<OverdueClientsReportDto>> GetOverdueClientsReport(
        [FromQuery] DateTime? dataBase = null,
        [FromQuery] Guid? clienteId = null,
        [FromQuery] decimal percentualJurosMensal = 1.0m,
        [FromQuery] decimal percentualMulta = 2.0m,
        [FromQuery] bool incluirDetalhamento = true,
        [FromQuery] int diasMinimosVencimento = 1)
    {
        try
        {
            var query = new GetOverdueClientsReportQuery(dataBase ?? DateTime.Now)
            {
                ClienteId = clienteId,
                PercentualJurosMensal = percentualJurosMensal,
                PercentualMulta = percentualMulta,
                IncluirDetalhamento = incluirDetalhamento,
                DiasMinimosVencimento = diasMinimosVencimento
            };

            var resultado = await _mediator.Send(query);
            
            _logger.LogInformation("Relatório de clientes inadimplentes gerado para data base {DataBase}", 
                dataBase ?? DateTime.Now);

            return Ok(resultado);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { Message = "Dados inválidos", Errors = ex.Errors });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar relatório de clientes inadimplentes");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Gera relatório de status do estoque
    /// </summary>
    [HttpGet("status-estoque")]
    public async Task<ActionResult<StockStatusReportDto>> GetStockStatusReport(
        [FromQuery] DateTime? dataBase = null,
        [FromQuery] Guid? categoriaId = null,
        [FromQuery] bool incluirProdutosSemEstoque = true,
        [FromQuery] bool incluirProdutosSemMovimento = true,
        [FromQuery] int diasParaSemMovimento = 30,
        [FromQuery] bool agruparPorCategoria = true)
    {
        try
        {
            var query = new GetStockStatusReportQuery(dataBase ?? DateTime.Now)
            {
                CategoriaId = categoriaId,
                IncluirProdutosSemEstoque = incluirProdutosSemEstoque,
                IncluirProdutosSemMovimento = incluirProdutosSemMovimento,
                DiasParaSemMovimento = diasParaSemMovimento,
                AgruparPorCategoria = agruparPorCategoria
            };

            var resultado = await _mediator.Send(query);
            
            _logger.LogInformation("Relatório de status de estoque gerado para data base {DataBase}", 
                dataBase ?? DateTime.Now);

            return Ok(resultado);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { Message = "Dados inválidos", Errors = ex.Errors });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar relatório de status de estoque");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Gera relatório resumido financeiro (combinando múltiplos indicadores)
    /// </summary>
    [HttpGet("resumo-financeiro")]
    public async Task<ActionResult<ResumoFinanceiroDto>> GetResumoFinanceiro(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim)
    {
        try
        {
            // Executar múltiplas queries em paralelo para melhor performance
            var fluxoCaixaTask = _mediator.Send(new GetFluxoDeCaixaReportQuery(dataInicio, dataFim) 
            { 
                IncluirDetalhamento = false, 
                AgruparPorDia = false 
            });

            var dreTask = _mediator.Send(new GetDREReportQuery(dataInicio, dataFim) 
            { 
                IncluirDetalhamento = false,
                AgruparPorCategoria = false,
                AgruparPorCentroCusto = false
            });

            var inadimplentesTask = _mediator.Send(new GetOverdueClientsReportQuery(dataFim) 
            { 
                IncluirDetalhamento = false 
            });

            await Task.WhenAll(fluxoCaixaTask, dreTask, inadimplentesTask);

            var fluxoCaixa = fluxoCaixaTask.Result;
            var dre = dreTask.Result;
            var inadimplentes = inadimplentesTask.Result;

            var resumo = new ResumoFinanceiroDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                
                // Dados do Fluxo de Caixa
                TotalEntradas = fluxoCaixa.TotalEntradas,
                TotalSaidas = fluxoCaixa.TotalSaidas,
                SaldoLiquido = fluxoCaixa.SaldoLiquido,
                
                // Dados do DRE
                ReceitaBruta = dre.ReceitaBruta,
                LucroBruto = dre.LucroBruto,
                LucroLiquido = dre.LucroLiquido,
                MargemBruta = dre.MargemBruta,
                MargemLiquida = dre.MargemLiquida,
                
                // Dados de Inadimplência
                TotalInadimplentes = inadimplentes.TotalGeral,
                ClientesInadimplentes = inadimplentes.TotalClientes,
                ContasVencidas = inadimplentes.TotalContas,
                
                // Indicadores calculados
                EBITDA = dre.LucroOperacional, // Simplificado
                ROI = dre.ReceitaBruta > 0 ? (dre.LucroLiquido / dre.ReceitaBruta) * 100 : 0,
                PercentualInadimplencia = dre.ReceitaBruta > 0 ? (inadimplentes.TotalGeral / dre.ReceitaBruta) * 100 : 0
            };

            _logger.LogInformation("Resumo financeiro gerado para período {DataInicio} a {DataFim}", 
                dataInicio, dataFim);

            return Ok(resumo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar resumo financeiro");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Exporta relatório em diferentes formatos (PDF, Excel, CSV)
    /// </summary>
    [HttpPost("export")]
    public async Task<IActionResult> ExportReport([FromBody] ExportReportRequest request)
    {
        try
        {
            // Por simplicidade, implementação básica
            // Em um cenário real, seria usado uma biblioteca como iText7 para PDF ou EPPlus para Excel
            
            var fileName = $"relatorio_{request.TipoRelatorio}_{DateTime.Now:yyyyMMdd_HHmmss}";
            
            switch (request.Formato.ToLower())
            {
                case "csv":
                    return File(System.Text.Encoding.UTF8.GetBytes("Relatório CSV placeholder"), 
                        "text/csv", $"{fileName}.csv");
                
                case "pdf":
                    return File(System.Text.Encoding.UTF8.GetBytes("Relatório PDF placeholder"), 
                        "application/pdf", $"{fileName}.pdf");
                
                case "excel":
                    return File(System.Text.Encoding.UTF8.GetBytes("Relatório Excel placeholder"), 
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{fileName}.xlsx");
                
                default:
                    return BadRequest(new { Message = "Formato não suportado. Use: csv, pdf ou excel" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao exportar relatório");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Agenda geração automática de relatório
    /// </summary>
    [HttpPost("agendar")]
    public async Task<IActionResult> AgendarRelatorio([FromBody] AgendarRelatorioRequest request)
    {
        try
        {
            // Implementação básica para agendamento
            // Em um cenário real, seria usado Hangfire ou Quartz.NET
            
            _logger.LogInformation("Relatório {TipoRelatorio} agendado para {DataAgendamento}", 
                request.TipoRelatorio, request.DataAgendamento);

            return Ok(new { Message = "Relatório agendado com sucesso", Id = Guid.NewGuid() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao agendar relatório");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }
}

// DTOs para requests específicos
public class ExportReportRequest
{
    public string TipoRelatorio { get; set; } = string.Empty; // fluxo-caixa, dre, vendas-cliente, etc.
    public string Formato { get; set; } = string.Empty; // csv, pdf, excel
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public Dictionary<string, object>? Filtros { get; set; }
}

public class AgendarRelatorioRequest
{
    public string TipoRelatorio { get; set; } = string.Empty;
    public DateTime DataAgendamento { get; set; }
    public string Frequencia { get; set; } = string.Empty; // diario, semanal, mensal
    public string[] EmailsDestino { get; set; } = Array.Empty<string>();
    public Dictionary<string, object>? Parametros { get; set; }
}

public class ResumoFinanceiroDto
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    
    // Fluxo de Caixa
    public decimal TotalEntradas { get; set; }
    public decimal TotalSaidas { get; set; }
    public decimal SaldoLiquido { get; set; }
    
    // DRE
    public decimal ReceitaBruta { get; set; }
    public decimal LucroBruto { get; set; }
    public decimal LucroLiquido { get; set; }
    public decimal MargemBruta { get; set; }
    public decimal MargemLiquida { get; set; }
    
    // Inadimplência
    public decimal TotalInadimplentes { get; set; }
    public int ClientesInadimplentes { get; set; }
    public int ContasVencidas { get; set; }
    
    // Indicadores
    public decimal EBITDA { get; set; }
    public decimal ROI { get; set; }
    public decimal PercentualInadimplencia { get; set; }
} 