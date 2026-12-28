using Controle_Estoque.Context;
using Controle_Estoque.Filters;
using Controle_Estoque.Models;
using Controle_Estoque.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Controle_Estoque.Controllers
{
    [LoginRequired]
    public class RelatoriosController : Controller
    {
        private readonly EstoqueContext _context;

        public RelatoriosController(EstoqueContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult RelatorioProdutos()
        {
            List<RelatorioValorTotalEstoqueViewModel> produtosPorCategoria = _context.Produtos
                .GroupBy(p => p.Categoria.Nome)
                .Select(grupo => new RelatorioValorTotalEstoqueViewModel
                {
                    Categoria = grupo.Key,
                    QuantidadeTotal = grupo.Sum(p => p.Quantidade),
                    ValorTotal = grupo.Sum(p => p.Quantidade * p.Preco)
                }).ToList();

            return View(produtosPorCategoria);
        }

        [HttpGet]
        public IActionResult RelatorioEstoqueBaixo()
        {
             List<RelatorioCategoriaEstoqueBaixoViewModel> produtos = _context.Produtos.
                Include(p => p.Categoria)
                .Where(p => p.Quantidade <= 5)
                .OrderBy(p => p.Quantidade)
                .ThenBy(p => p.Nome)
                .Select(grupo => new RelatorioCategoriaEstoqueBaixoViewModel
                {
                    NomeProduto = grupo.Nome,
                    Categoria = grupo.Categoria.Nome,
                    Quantidade = grupo.Quantidade
                })
                .ToList();

            return View(produtos);
        }

        [HttpGet]
        public IActionResult RelatorioPrecoProdutos(bool crescente = true)
        {
            //List<RelatorioPrecoProdutosViewModel> produtos = _context.Produtos
            //    .Include(p => p.Categoria)
            //    .OrderBy(p => crescente ? p.Preco : -p.Preco)
            //    .Select(p => new RelatorioPrecoProdutosViewModel
            //    {
            //        NomeProduto = p.Nome,
            //        CategoriaProduto = p.Categoria.Nome,
            //        PrecoProduto = p.Preco
            //    }).ToList();

            IQueryable<Produto> consulta = _context.Produtos
                .Include(p => p.Categoria);

            if (crescente)
            {
                consulta = consulta.OrderBy(p => p.Preco);
            }
            else
            {
                consulta = consulta.OrderByDescending(p => p.Preco);
            }


            List<RelatorioPrecoProdutosViewModel> produtos = consulta
                .Select(p => new RelatorioPrecoProdutosViewModel
                {
                    NomeProduto = p.Nome,
                    CategoriaProduto = p.Categoria.Nome,
                    PrecoProduto = p.Preco
                }).ToList();

            return View(produtos);
        }
    }
}
