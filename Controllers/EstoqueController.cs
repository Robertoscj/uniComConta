using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uniComConta.Application.Commands.Estoque;
using uniComConta.Application.DTOs.Estoque;
using uniComConta.Application.Queries.Estoque;
using uniComConta.Application.DTOs.Relatorio;
using uniComConta.Application.DTOs.Relatorios;
using uniComConta.Domain.Enums;

namespace uniComConta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EstoqueController : ControllerBase
{
    private readonly IMediator _mediator;

    public EstoqueController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém estoque de um produto específico
    /// </summary>
    /// <param name="produtoId">ID do produto</param>
    /// <returns>Informações do estoque do produto</returns>
    [HttpGet("produto/{produtoId}")]
    public async Task<ActionResult<EstoqueResponseDto>> GetEstoqueProduto(Guid produtoId)
    {
        try
        {
            var query = new GetEstoqueByProdutoQuery(produtoId);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("Produto não encontrado no estoque");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar estoque do produto: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém relatório de estoque
    /// </summary>
    /// <returns>Relatório de estoque</returns>
    [HttpGet("relatorio")]
    public async Task<ActionResult<IEnumerable<RelatorioEstoqueDto>>> GetRelatorioEstoque()
    {
        try
        {
            var query = new GetRelatorioEstoqueQuery(DateTime.Now);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao gerar relatório de estoque: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém produtos com estoque baixo
    /// </summary>
    /// <returns>Lista de produtos com estoque baixo</returns>
    [HttpGet("estoque-baixo")]
    public async Task<ActionResult<IEnumerable<EstoqueResponseDto>>> GetEstoqueBaixo()
    {
        try
        {
            var query = new GetProdutosEstoqueBaixoQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar produtos com estoque baixo: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém produtos com estoque zerado
    /// </summary>
    /// <returns>Lista de produtos com estoque zerado</returns>
    [HttpGet("estoque-zerado")]
    public async Task<ActionResult<IEnumerable<EstoqueResponseDto>>> GetEstoqueZerado()
    {
        try
        {
            var query = new GetProdutosEstoqueZeradoQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar produtos com estoque zerado: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém movimentações de estoque com filtros
    /// </summary>
    /// <param name="produtoId">ID do produto (opcional)</param>
    /// <param name="dataInicio">Data de início (opcional)</param>
    /// <param name="dataFim">Data de fim (opcional)</param>
    /// <returns>Lista de movimentações</returns>
    [HttpGet("movimentacoes")]
    public async Task<ActionResult<IEnumerable<MovimentacaoEstoqueResponseDto>>> GetMovimentacoes(
        [FromQuery] Guid? produtoId = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null)
    {
        try
        {
            var query = new GetMovimentacoesEstoqueQuery
            {
                ProdutoId = produtoId,
                DataInicio = dataInicio,
                DataFim = dataFim
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar movimentações de estoque: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém valor total do estoque
    /// </summary>
    /// <returns>Valor total do estoque</returns>
    [HttpGet("valor-total")]
    public async Task<ActionResult<decimal>> GetValorTotalEstoque()
    {
        try
        {
            var query = new GetValorTotalEstoqueQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao calcular valor total do estoque: {ex.Message}");
        }
    }

    /// <summary>
    /// Processa entrada de estoque
    /// </summary>
    /// <param name="request">Dados da entrada</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("entrada")]
    public async Task<ActionResult<MovimentacaoEstoqueResponseDto>> EntradaEstoque([FromBody] EntradaEstoqueRequestDto request)
    {
        try
        {
            var command = new EntradaEstoqueCommand(request);
            var result = await _mediator.Send(command);

            if (result == null)
                return BadRequest("Não foi possível processar a entrada de estoque");

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao processar entrada de estoque: {ex.Message}");
        }
    }

    /// <summary>
    /// Processa saída de estoque
    /// </summary>
    /// <param name="request">Dados da saída</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("saida")]
    public async Task<ActionResult<MovimentacaoEstoqueResponseDto>> SaidaEstoque([FromBody] SaidaEstoqueRequestDto request)
    {
        try
        {
            var command = new SaidaEstoqueCommand(request);
            var result = await _mediator.Send(command);

            if (result == null)
                return BadRequest("Não foi possível processar a saída de estoque");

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
            return BadRequest($"Erro ao processar saída de estoque: {ex.Message}");
        }
    }

    /// <summary>
    /// Processa ajuste de estoque
    /// </summary>
    /// <param name="request">Dados do ajuste</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("ajuste")]
    public async Task<ActionResult<MovimentacaoEstoqueResponseDto>> AjusteEstoque([FromBody] AjusteEstoqueRequestDto request)
    {
        try
        {
            var command = new AjusteEstoqueCommand(request);
            var result = await _mediator.Send(command);

            if (result == null)
                return BadRequest("Não foi possível processar o ajuste de estoque");

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao processar ajuste de estoque: {ex.Message}");
        }
    }

    /// <summary>
    /// Processa transferência entre produtos
    /// </summary>
    /// <param name="request">Dados da transferência</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("transferencia")]
    public async Task<ActionResult<List<MovimentacaoEstoqueResponseDto>>> TransferenciaEstoque([FromBody] TransferenciaEstoqueRequestDto request)
    {
        try
        {
            var command = new TransferenciaEstoqueCommand(request);
            var result = await _mediator.Send(command);

            if (result == null || result.Count == 0)
                return BadRequest("Não foi possível processar a transferência de estoque");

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
            return BadRequest($"Erro ao processar transferência de estoque: {ex.Message}");
        }
    }

    /// <summary>
    /// Configura limites de estoque para um produto
    /// </summary>
    /// <param name="request">Dados da configuração</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("configurar")]
    public async Task<ActionResult<EstoqueResponseDto>> ConfigurarEstoque([FromBody] ConfigurarEstoqueRequestDto request)
    {
        try
        {
            var command = new ConfigurarEstoqueCommand(request);
            var result = await _mediator.Send(command);

            if (result == null)
                return BadRequest("Não foi possível configurar o estoque");

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao configurar estoque: {ex.Message}");
        }
    }

    /// <summary>
    /// Verifica disponibilidade de estoque
    /// </summary>
    /// <param name="produtoId">ID do produto</param>
    /// <param name="quantidade">Quantidade desejada</param>
    /// <returns>True se há estoque disponível</returns>
    [HttpGet("verificar-disponibilidade/{produtoId}")]
    public async Task<ActionResult<bool>> VerificarDisponibilidade(Guid produtoId, [FromQuery] decimal quantidade)
    {
        try
        {
            var query = new VerificarDisponibilidadeEstoqueQuery(produtoId, quantidade);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao verificar disponibilidade: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém produtos por categoria
    /// </summary>
    /// <param name="categoriaId">ID da categoria</param>
    /// <returns>Lista de produtos da categoria</returns>
    [HttpGet("categoria/{categoriaId}")]
    public async Task<ActionResult<IEnumerable<EstoquePorCategoriaDto>>> GetPorCategoria(Guid categoriaId)
    {
        try
        {
            var query = new GetEstoquePorCategoriaQuery(DateTime.Now);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar estoque por categoria: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém distribuição de estoque por categoria
    /// </summary>
    /// <returns>Distribuição por categoria</returns>
    [HttpGet("distribuicao-categoria")]
    public async Task<ActionResult<IEnumerable<DistribuicaoEstoqueCategoriaDto>>> GetDistribuicaoCategoria()
    {
        try
        {
            var query = new GetDistribuicaoEstoqueCategoriaQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao obter distribuição por categoria: {ex.Message}");
        }
    }
} 