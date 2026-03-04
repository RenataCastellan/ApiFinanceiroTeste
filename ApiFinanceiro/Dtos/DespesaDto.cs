using System.ComponentModel.DataAnnotations;

namespace ApiFinanceiro.Dtos
{
    public class DespesaDto
    {
        [Required(ErrorMessage = "Descricação obrigatória")]
        [MinLength(5, ErrorMessage = "No minimo 5 caracteres")]
        public required string Descricao { get; set; }

        [Required(ErrorMessage = "O campo categoria é obrigatório")]
        public required string Categoria { get; set; }

        [Required(ErrorMessage = "O campo valor é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage ="O valor deve ser maior que zero")]
        public required decimal Valor { get; set; }

        [Required(ErrorMessage = "O campo Data Vencimento é obrigatório")]
        public required DateOnly DataVencimento { get; set; }

        public required DateTime DataPagamento { get; set; }

    }
}
