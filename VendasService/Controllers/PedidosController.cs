using Microsoft.AspNetCore.Mvc;
using VendasService.Data;
using VendasService.Models;
using System.Linq;
using VendasService.Clients;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VendasService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly VendasContext _context;
        private readonly EstoqueClient _estoqueClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PedidosController(VendasContext context, EstoqueClient estoqueClient, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _estoqueClient = estoqueClient;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpPost("debug-dto")]
        public IActionResult DebugDtoEndpoint([FromBody] CreatePedidoDto pedidoDto)
        {
            if (pedidoDto == null)
            {
                return BadRequest("DTO é nulo");
            }

            return Ok(new
            {
                Mensagem = "DTO recebido com sucesso!",
                ProdutoId = pedidoDto.ProdutoId,
                Produto = pedidoDto.Produto,
                Quantidade = pedidoDto.Quantidade,
                TipoProdutoId = pedidoDto.ProdutoId.GetType().Name,
                TipoProduto = pedidoDto.Produto?.GetType().Name,
                TipoQuantidade = pedidoDto.Quantidade.GetType().Name
            });
        }

        [HttpPost("debug")]
        public IActionResult DebugEndpoint([FromBody] object rawData)
        {
            return Ok(new
            {
                Mensagem = "Dados recebidos crus",
                Dados = rawData,
                Tipo = rawData?.GetType().Name
            });
        }

        [HttpPost("test-simple")]
        public IActionResult TestSimple()
        {
            // Teste simples sem DTO - apenas para ver se o endpoint funciona
            return Ok(new { Mensagem = "Endpoint funciona!", Data = DateTime.Now });
        }

        [HttpPost("test-db")]
        public IActionResult TestDatabase()
        {
            try
            {
                // Teste simples de conexão com o banco
                var count = _context.Pedidos.Count();
                return Ok(new
                {
                    Mensagem = "Conexão com BD OK",
                    TotalPedidos = count,
                    Database = _context.Database.GetDbConnection().Database
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Erro = "Falha na conexão com BD",
                    Detalhes = ex.Message,
                    InnerException = ex.InnerException?.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] Pedido pedido)
        {
            if (pedido == null)
                return BadRequest("Pedido inválido");

            pedido.Status = "Pendente";
            pedido.DataCriacao = DateTime.Now;

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return Ok(new { Mensagem = "Pedido criado!", Pedido = pedido });
        }

        [HttpPost("direct")]
        public IActionResult CriarDirect([FromBody] Pedido pedidoDirect)
        {
            // Endpoint alternativo recebendo Pedido diretamente
            if (pedidoDirect == null)
                return BadRequest("Pedido direto inválido");

            try
            {
                pedidoDirect.Status = "Pendente";
                pedidoDirect.DataCriacao = DateTime.Now;

                _context.Pedidos.Add(pedidoDirect);
                _context.SaveChanges();

                return Ok(new
                {
                    Mensagem = "Pedido direto criado!",
                    Pedido = pedidoDirect
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Erro = "Falha ao criar pedido direto",
                    Detalhes = ex.Message
                });
            }
        }

        [HttpGet]
        public IActionResult ObterTodos()
        {
            try
            {
                var pedidos = _context.Pedidos.ToList();
                return Ok(new
                {
                    Total = pedidos.Count,
                    Pedidos = pedidos
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Erro = "Falha ao buscar pedidos",
                    Detalhes = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Pedido pedido)
        {
            var pedidoBanco = _context.Pedidos.Find(id);

            if (pedidoBanco == null)
                return NotFound();

            pedidoBanco.Produto = pedido.Produto;
            pedidoBanco.Status = pedido.Status;
            pedidoBanco.Quantidade = pedido.Quantidade;
            pedidoBanco.DataCriacao = pedido.DataCriacao;

            _context.Update(pedidoBanco);
            _context.SaveChanges();

            return Ok(pedidoBanco);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var pedidoBanco = _context.Pedidos.Find(id);

            if (pedidoBanco == null)
                return NotFound();

            _context.Pedidos.Remove(pedidoBanco);
            _context.SaveChanges();

            return NoContent();
        }
    }
}