namespace Controle_Estoque.ViewModels
{
    public class RelatorioValorTotalEstoqueViewModel
    {
        public string Categoria { get; set; } = string.Empty;

        public int QuantidadeTotal { get; set; }

        public double ValorTotal { get; set; }
    }
}