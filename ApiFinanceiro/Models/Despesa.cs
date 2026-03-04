namespace ApiFinanceiro.Models
{
    public class Despesa
    {
        public Guid Id { get; set; } = Guid.NewGuid(); //comando para o id ser autoincrement
        public required  string Descricao { get; set; }
        public required string Categoria { get; set; }
        public required decimal Valor { get; set; }
        public required DateOnly DataVencimento { get; set; }
        public required string Situação { get; set; }
        public DateTime? DataPagamento { get; set; }
    }
}
