using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace trilha_net_desenvolvimento_copilot.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ValidacaoController : Controller
    {
        private readonly ILogger<ValidacaoController> _logger;

        public ValidacaoController(ILogger<ValidacaoController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Identifica a bandeira do cartão de crédito/débito
        /// </summary>
        [HttpPost("identificar-bandeira")]
        public IActionResult IdentificarBandeira([FromBody] CartaoNumeroRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Numero))
            {
                return BadRequest("Número do cartão não fornecido.");
            }

            if (!request.Numero.All(char.IsDigit))
            {
                return BadRequest("Número do cartão deve conter apenas dígitos.");
            }

            string bandeira = IdentificaBandeira(request.Numero);

            return Ok(new { 
                Numero = request.Numero,
                Bandeira = bandeira 
            });
        }

        /// <summary>
        /// Valida o número do cartão usando o algoritmo de Luhn
        /// </summary>
        [HttpPost("validar-numero")]
        public IActionResult ValidarNumero([FromBody] CartaoNumeroRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Numero))
            {
                return BadRequest("Número do cartão não fornecido.");
            }

            if (!request.Numero.All(char.IsDigit))
            {
                return BadRequest("Número do cartão deve conter apenas dígitos.");
            }

            bool isValido = ValidaNumeroCartao(request.Numero);

            return Ok(new { 
                Numero = request.Numero,
                Valido = isValido,
                Mensagem = isValido ? "Número do cartão é válido." : "Número do cartão é inválido."
            });
        }

        /// <summary>
        /// Valida o CVV do cartão
        /// </summary>
        [HttpPost("validar-cvv")]
        public IActionResult ValidarCvv([FromBody] CvvRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Cvv))
            {
                return BadRequest("CVV não fornecido.");
            }

            bool isValido = ValidaCvv(request.Cvv);

            return Ok(new { 
                Cvv = request.Cvv,
                Valido = isValido,
                Mensagem = isValido ? "CVV é válido." : "CVV deve conter 3 ou 4 dígitos."
            });
        }

        /// <summary>
        /// Valida o cartão completo (número e CVV)
        /// </summary>
        [HttpPost("validar-completo")]
        public IActionResult ValidarCompleto([FromBody] CartaoCompletoRequest request)
        {
            if (request == null)
            {
                return BadRequest("Dados do cartão não fornecidos.");
            }

            if (string.IsNullOrEmpty(request.Numero))
            {
                return BadRequest("Número do cartão não fornecido.");
            }

            if (string.IsNullOrEmpty(request.Cvv))
            {
                return BadRequest("CVV não fornecido.");
            }

            bool numeroValido = ValidaNumeroCartao(request.Numero);
            bool cvvValido = ValidaCvv(request.Cvv);
            string bandeira = IdentificaBandeira(request.Numero);

            return Ok(new { 
                Numero = request.Numero,
                NumeroValido = numeroValido,
                Cvv = request.Cvv,
                CvvValido = cvvValido,
                Bandeira = bandeira,
                CartaoValido = numeroValido && cvvValido
            });
        }

        /// <summary>
        /// Identifica a bandeira do cartão baseado no número
        /// </summary>
        private string IdentificaBandeira(string numero)
        {
            if (numero.StartsWith("4"))
                return "Visa";

            if (numero.StartsWith("5") && numero.Length > 1)
            {
                if (numero.StartsWith("51") || numero.StartsWith("52") || 
                    numero.StartsWith("53") || numero.StartsWith("54") || numero.StartsWith("55"))
                    return "Mastercard";
                
                // Faixa 2221-2720
                if (numero.StartsWith("2"))
                {
                    int primeiros4 = int.Parse(numero.Substring(0, 4));
                    if (primeiros4 >= 2221 && primeiros4 <= 2720)
                        return "Mastercard";
                }
            }

            if (numero.StartsWith("34") || numero.StartsWith("37"))
                return "American Express";

            if (numero.StartsWith("300") || numero.StartsWith("301") || numero.StartsWith("302") ||
                numero.StartsWith("303") || numero.StartsWith("304") || numero.StartsWith("305") ||
                numero.StartsWith("36") || numero.StartsWith("38"))
                return "Diners Club";

            if (numero.StartsWith("6011") || numero.StartsWith("65"))
                return "Discover";

            if (numero.StartsWith("644") || numero.StartsWith("645") || numero.StartsWith("646") ||
                numero.StartsWith("647") || numero.StartsWith("648") || numero.StartsWith("649"))
                return "Discover";

            if (numero.StartsWith("622126") || numero.StartsWith("622925"))
                return "Discover";

            if (numero.StartsWith("3528") || numero.StartsWith("3529"))
                return "JCB";

            for (int i = 3530; i <= 3589; i++)
            {
                if (numero.StartsWith(i.ToString()))
                    return "JCB";
            }

            if (numero.StartsWith("4011") || numero.StartsWith("4312") || numero.StartsWith("4389") ||
                numero.StartsWith("4514") || numero.StartsWith("4576") || numero.StartsWith("5067") ||
                numero.StartsWith("5090") || numero.StartsWith("6277") || numero.StartsWith("6362") ||
                numero.StartsWith("6363"))
                return "Elo";

            if (numero.StartsWith("6504") || numero.StartsWith("6505"))
                return "Elo";

            if (numero.StartsWith("3841") || numero.StartsWith("6062"))
                return "Hipercard";

            if (numero.StartsWith("50"))
                return "Aura";

            if (numero.StartsWith("8699"))
                return "Voyager";

            if (numero.StartsWith("2014") || numero.StartsWith("2149"))
                return "EnRoute";

            return "Desconhecida";
        }

        /// <summary>
        /// Valida o número do cartão usando o algoritmo de Luhn
        /// </summary>
        private bool ValidaNumeroCartao(string numero)
        {
            if (string.IsNullOrEmpty(numero) || !numero.All(char.IsDigit))
                return false;

            // Algoritmo de Luhn
            int sum = 0;
            bool isEven = false;

            for (int i = numero.Length - 1; i >= 0; i--)
            {
                int digit = numero[i] - '0';

                if (isEven)
                {
                    digit *= 2;
                    if (digit > 9)
                        digit -= 9;
                }

                sum += digit;
                isEven = !isEven;
            }

            return (sum % 10) == 0;
        }

        /// <summary>
        /// Valida o CVV (3 ou 4 dígitos)
        /// </summary>
        private bool ValidaCvv(string cvv)
        {
            if (string.IsNullOrEmpty(cvv) || !cvv.All(char.IsDigit))
                return false;

            return cvv.Length == 3 || cvv.Length == 4;
        }
    }

    public class CartaoNumeroRequest
    {
        public string Numero { get; set; }
    }

    public class CvvRequest
    {
        public string Cvv { get; set; }
    }

    public class CartaoCompletoRequest
    {
        public string Numero { get; set; }
        public string Cvv { get; set; }
    }
}