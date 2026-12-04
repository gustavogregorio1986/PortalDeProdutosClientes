using PortalDeProdutosClientes.Dominain.DTOs;
using PortalDeProdutosClientes.Dominain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalDeProdutosClientes.Dominain.Services
{
    public interface IProdutoService
    {
        Task<Produto> AdicionarProduto(Produto produto);

        Task<List<Produto>> ListarTodosProdutos();

        Task AtualizarProdutoAsync(Produto produto);
        Task<bool> DeletarProdutoAsync(int id);
        Task<Produto?> BuscarPorIdAsync(int id);

        Task<GraficoDadosDto> ObterGraficoEstoqueAsync(int top = 6, CancellationToken ct = default);
        Task<GraficoDadosDto> ObterGraficoPrecoAsync(int top = 6, CancellationToken ct = default);
    }
}

