using Microsoft.EntityFrameworkCore;
using PortalDeProdutosClientes.Data.Data;
using PortalDeProdutosClientes.Dominain.Entidades;
using PortalDeProdutosClientes.Dominain.DTOs;
using PortalDeProdutosClientes.Dominain.Repository.Interface;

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
            await _context.Produtos.AddAsync(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<List<Produto>> ListarTodosProdutos()
        {
            return await _context.Produtos
                .AsNoTracking()
                .Include(p => p.Pagamentos)
                .ToListAsync();
        }

        public async Task AtualizarAsync(Produto produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
        }

        public async Task DeletarAsync(int id)
        {
            var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
            if (produto is not null)
            {
                _context.Produtos.Remove(produto);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Produto?> BuscarPorIdAsync(int id)
        {
            return await _context.Produtos
                .AsNoTracking()
                .Include(p => p.Pagamentos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<GraficoResumoItemDto>> ObterResumoEstoqueProdutosAsync(
     int top,
     CancellationToken ct = default)
        {
            return await _context.Produtos
                .AsNoTracking()
                .OrderBy(p => p.NomeProduto)
                .Take(top)
                .Select(p => new GraficoResumoItemDto(
                    p.NomeProduto,
                    (decimal)p.Pagamentos.Count()
                ))
                .ToListAsync(ct);
        }

        public async Task<List<GraficoResumoItemDto>> ObterResumoPrecoProdutosAsync(
    int top,
    CancellationToken ct = default)
        {
            return await _context.Produtos
                .AsNoTracking()
                .OrderByDescending(p => p.Preco) // troque para o nome exato da propriedade de preço em Produto
                .Take(top)
                .Select(p => new GraficoResumoItemDto(
                    p.NomeProduto,
                    p.Preco
                ))
                .ToListAsync(ct);
        }
    }
}