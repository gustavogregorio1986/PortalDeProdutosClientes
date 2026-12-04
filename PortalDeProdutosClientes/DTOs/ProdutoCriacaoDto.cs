using PortalDeProdutosClientes.DTOs;

public class ProdutoCriacaoDto
{
    public int Id { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Preco { get; set; }
    public int UnidadesRestantes { get; set; }
    public DateTime DataFabricacao { get; set; }

    // Tornar anulável evita enviar 0 quando nenhum cliente é selecionado no cadastro
    public int? ClienteId { get; set; }

    public List<PagamentoCriacaoDto> Pagamentos { get; set; } = new();
}