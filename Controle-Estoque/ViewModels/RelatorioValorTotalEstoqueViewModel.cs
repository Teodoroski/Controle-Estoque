namespace Controle_Estoque.ViewModels
{
    public class RelatorioValorTotalEstoqueViewModel
    {
        public List<RelatorioCategoriaViewModel> ProdutosPorCategoria { get; set; } = new();

        public double ValorTotal { get; set; }
    }
}