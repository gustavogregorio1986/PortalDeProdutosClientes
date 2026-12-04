using Microsoft.EntityFrameworkCore;
using PortalDeProdutosClientes.Data.Data;
using PortalDeProdutosClientes.Dominain.Entidades;
using PortalDeProdutosClientes.Dominain.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalDeProdutosClientes.Repository.Repositorio
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Produto> AdicionarProduto(Produto produto) 
        {
            await _context.AddAsync(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<List<Produto>> ListarTodosProdutos()
        {
            return await _context.Produtos.Include(p => p.Pagamentos).ToListAsync();
        }

        public async Task AtualizarAsync(Produto produto)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
        }

        public async Task DeletarAsync(int id)
        {
           await _context.Produtos
            .Include(c => c.Pagamentos)
            .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Produto?> BuscarPorIdAsync(int id)
        {
           return await _context.Produtos.Include(c => c.Pagamentos)
              .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
