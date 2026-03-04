using ApiFinanceiro.Dtos;
using ApiFinanceiro.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiFinanceiro.Controllers
{
    [Route("/despesas")]
    [ApiController]
    public class DespesaControler : ControllerBase
    {
        private static List<Despesa> listaDespesa = new()
        {
            new Despesa {
                Descricao = "Internet",
                Valor = 150, Categoria = "Moradia",
                DataVencimento = new DateOnly(2006, 03, 15),
                Situação = "Aberto" 
            },

            new Despesa {
                Descricao = "Agua",
                Valor = 80, Categoria = "Moradia",
                DataVencimento = new DateOnly(2006, 03, 15),
                Situação = "Aberto"
            },
            new Despesa {
                Descricao = "Energia",
                Valor = 500, Categoria = "Moradia",
                DataVencimento = new DateOnly(2006, 03, 15),
                Situação = "Aberto"
            }
        };

        [HttpGet()]
        public ActionResult FindAll()
        {
            return Ok(listaDespesa);
        }

        [HttpPost()]
        public ActionResult Create([FromBody] DespesaDto novaDespesa)
    
        {

            var despesa = new Despesa
            {
                Descricao = novaDespesa.Descricao,
                Valor = novaDespesa.Valor,
                Categoria = novaDespesa.Categoria,
                DataVencimento = novaDespesa.DataVencimento,
                Situação = "Aberto"
            };

            listaDespesa.Add(despesa);

            return Created("", despesa);
        }

        [HttpGet("{id}")]
        public ActionResult FindById(Guid id)
        {
            var despesa = listaDespesa.FirstOrDefault(d => d.Id == id);
            if (despesa == null)
            {
                return NotFound(new { mensagem = "Despesa não encontrada" });
            }
            return Ok(despesa);
        }

        [HttpPut("{id}")]

        public ActionResult Update(Guid id, [FromBody] DespesaUpdateDto despesaDto)
        {
            var despesa = listaDespesa.FirstOrDefault(de => de.Id == id);

            if (despesa == null)
            {
                return NotFound(new { mensagem = $"Despesa #{id} não encontrada"});


            }

            var dataPagamento = new DateTime(despesaDto.DataPagamento.Year, despesaDto.DataPagamento.Month, despesaDto.DataPagamento.Day);

            despesa.Descricao = despesaDto.Descricao;
            despesa.DataVencimento = despesaDto.DataVencimento;
            despesa.Categoria = despesaDto.Categoria;
            despesa.Situação = despesaDto.Situação;
            despesa.DataPagamento = dataPagamento;

            return Ok(despesa);
        }

        [HttpDelete("{id}")]

        public ActionResult Remove(Guid id)
        {
            var despesa = listaDespesa.FirstOrDefault(de => de.Id == id);

            if (despesa == null)
            {
                return NotFound(new { mensagem = $"Despesa #{id} não encontrada" });


            }

            listaDespesa.Remove(despesa);


            return NoContent();
        }
    }
}
