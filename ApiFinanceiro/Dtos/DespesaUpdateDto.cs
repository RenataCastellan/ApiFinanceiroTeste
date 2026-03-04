using System.ComponentModel.DataAnnotations;

namespace ApiFinanceiro.Dtos
{
    public class DespesaUpdateDto : DespesaDto
    {
        [Required]
        public required string Situação { get; set; }  
    }
}
