using AtividadeHumbertoLista01.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;



namespace AtividadeHumbertoLista01.Controllers

{
    [ApiController]
    [Route("api/[controller]")]

    public class FreteController : ControllerBase
    {
        private readonly Dictionary<string, float> tarifasEstado = new Dictionary<string, float>
        {
            { "SP", 50f },
            { "RJ", 60f },
            { "MG", 55f }
        };


        private const float taxaPorCm3 = 0.01f;

        [HttpPost]
        public IActionResult CalcularFrete([FromBody] ProdutoFrete produto)
        {
            if (produto == null)
            {
                return BadRequest("Produto não pode ser nulo.");
            }
                float volume = produto.Altura * produto.Largura * produto.Comprimento;
                float taxastado = tarifasEstado.ContainsKey(produto.UF) ? tarifasEstado[produto.UF] : 70f;
                float valorFrete = (produto.Peso * 10f) + (volume * taxaPorCm3) + taxastado;

                return Ok(new
                {
                    produto.Nome,
                    Volume = volume,
                    ValorFrete = valorFrete
                });
            }
        }
    }

