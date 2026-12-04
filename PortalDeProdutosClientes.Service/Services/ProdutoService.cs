using PortalDeProdutosClientes.Dominain.DTOs;
using PortalDeProdutosClientes.Dominain.Entidades;
using PortalDeProdutosClientes.Dominain.Repository.Interface;
using PortalDeProdutosClientes.Dominain.Services;
using PortalDeProdutosClientes.Repository.Repositorio;


namespace PortalDeProdutosClientes.Service.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }


        public async Task<Produto> AdicionarProduto(Produto produto)
        {
            return await _repository.AdicionarProduto(produto);
        }

        public Task<Produto> AdiocinarProduto(Produto produto)
        {
            throw new NotImplementedException();
        }

        public async Task AtualizarProdutoAsync(Produto produto)
        {
            await _repository.AtualizarAsync(produto);
        }

        public async Task<Produto?> BuscarPorIdAsync(int id)
        {
            return await _repository.BuscarPorIdAsync(id);
        }

        public async Task<bool> DeletarProdutoAsync(int id)
        {
            var produto = await _repository.BuscarPorIdAsync(id);
            if (produto == null) return false;

            await _repository.DeletarAsync(id);
            return true;
        }

        public async Task<List<Produto>> ListarTodosProdutos()
        {
            return await _repository.ListarTodosProdutos();
        }

        public async Task<GraficoDadosDto> ObterGraficoEstoqueAsync(
         int top = 6,
         CancellationToken ct = default)
        {
            var limite = NormalizarTop(top);
            var itens = await _repository.ObterResumoEstoqueProdutosAsync(limite, ct);

            return MapearParaGrafico(itens);
        }

        public async Task<GraficoDadosDto> ObterGraficoPrecoAsync(
            int top = 6,
            CancellationToken ct = default)
        {
            var limite = NormalizarTop(top);
            var itens = await _repository.ObterResumoPrecoProdutosAsync(limite, ct);

            return MapearParaGrafico(itens);
        }

        private static int NormalizarTop(int top)
        {
            return top is < 1 or > 50 ? 6 : top;
        }

        private static GraficoDadosDto MapearParaGrafico(IEnumerable<GraficoResumoItemDto> itens)
        {
            var lista = itens.ToList();

            return new GraficoDadosDto(
                Labels: lista.Select(x => x.Label).ToList(),
                Valores: lista.Select(x => x.Valor).ToList()
            );
        }
    }
}
