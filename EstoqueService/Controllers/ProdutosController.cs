using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstoqueService.Data;
using EstoqueService.Models;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueService.Controllers
{
    [ApiController]
    [Route("estoque/produtos")]
    public class ProdutosController : ControllerBase
    {
        private readonly EstoqueContext _context;
        public ProdutosController(EstoqueContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Criar([FromBody] Produto produto)
        {
            if (produto == null)
                return BadRequest("Produto veio nulo");

            _context.Add(produto);
            _context.SaveChanges();
            return Ok(produto);
        }

        [HttpGet]
        public IActionResult Obtertodos()
        {
            var produto = _context.Produtos.ToList();
            return Ok(produto);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Produto produto)
        {
            var produtoBanco = _context.Produtos.Find(id);

            if (produtoBanco == null)
                return NotFound();

            produtoBanco.Nome = produto.Nome;
            produtoBanco.Preco = produto.Preco;
            produtoBanco.Quantidade = produto.Quantidade;
            _context.Update(produtoBanco);
            _context.SaveChanges();
            return Ok(produtoBanco);
        }
        
        [HttpPatch("{id}/quantidade")]
        public IActionResult AtualizarQuantidade(int id, [FromBody] int quantidade)
        {
            var produtoBanco = _context.Produtos.Find(id);

            if (produtoBanco == null)
                return NotFound();

            produtoBanco.Quantidade = quantidade;
            _context.Update(produtoBanco);
            _context.SaveChanges();

            return Ok(produtoBanco);
        }


        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var produtoBanco = _context.Produtos.Find(id);

            if (produtoBanco == null)
                return NotFound();


            _context.Produtos.Remove(produtoBanco);
            _context.SaveChanges();
            return NoContent();
        }
    }
}