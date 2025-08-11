using GranStore.Models;

namespace Produto.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string descricao { get; set; }
    public Categoria Categoria { get; set; }
    public int QtdeEstoque { get; set; }
    public decimal ValorCusto { get; set; }
    public decimal Valorvenda { get; set; }
}