using App.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace App.Controllers
{
    public class DashboardController : Controller
    {
        // Só abre as páginas. A tela é do Angular (front/); os dados vêm das rotas /api.
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("/Medir")]
        public IActionResult Medir()
        {
            return View();
        }

        [HttpGet("/Retorno")]
        public IActionResult Retorno()
        {
            return View();
        }

        // Carros com a última medição e a previsão de cada pneu.
        [HttpGet("/api/carros")]
        public IActionResult Carros([FromServices] IWebHostEnvironment ambiente)
        {
            var carros = Armazem.Para(HttpContext, ambiente).Carros();

            return Json(new
            {
                carros = carros.Select(carro => new
                {
                    carro.Placa,
                    carro.Modelo,
                    carro.PessoaId,
                    carro.Cliente,
                    carro.Telefone,
                    medida = carro.MedidaDoPneu,
                    km = carro.Medicoes[^1].Km,
                    dot = carro.Medicoes[^1].Dot,
                    pneus = carro.Medicoes[^1].Pneus,
                    previsoes = carro.Medicoes[^1].Pneus.Keys.ToDictionary(
                        posicao => posicao,
                        posicao => CalculoDePrevisao.Calcular(carro.Medicoes, posicao, Relogio.Hoje))
                })
            });
        }

        // Cadastro do ERP, só para leitura. Pede três letras para não devolver a lista inteira.
        [HttpGet("/api/clientes")]
        public IActionResult Clientes(string? busca, [FromServices] IWebHostEnvironment ambiente)
        {
            var texto = (busca ?? "").Trim();
            return Json(texto.Length < 3
                ? Array.Empty<ClienteErp>()
                : Armazem.Para(HttpContext, ambiente).BuscarClientes(texto));
        }

        // Os dois envios levam o código antifalsificação da página, conferido pela proteção do app inteiro.
        [HttpPost("/api/medicoes")]
        public IActionResult GravarMedicao(
            [FromBody] MedicaoRecebida medicao,
            [FromServices] IWebHostEnvironment ambiente)
        {
            var erro = medicao.Gravar(Armazem.Para(HttpContext, ambiente));
            return erro == null ? NoContent() : BadRequest(new { erro });
        }

        [HttpGet("/api/retorno")]
        public IActionResult ListaDeRetornos([FromServices] IWebHostEnvironment ambiente)
        {
            var armazem = Armazem.Para(HttpContext, ambiente);
            var carros = armazem.Carros();
            var visitas = carros.ToDictionary(c => c.Placa, c => c.VisitaId);
            var avisados = armazem.Avisados(visitas.Values);
            var itens = carros
                .Select(carro => ListaDeRetorno.Montar(carro, Relogio.Hoje))
                .OfType<ItemDeRetorno>()
                .OrderBy(item => item.Periodo).ThenByDescending(item => item.Vencidos).ThenBy(item => item.Data)
                .Select(item => new { item, avisado = avisados.Contains(visitas[item.Placa]) });

            return Json(new { hoje = Relogio.Hoje.ToString("yyyy-MM-dd"), itens });
        }

        public record Aviso(bool Avisado);

        [HttpPost("/api/retorno/{placa}/aviso")]
        public IActionResult MarcarAviso(
            string placa,
            [FromBody] Aviso aviso,
            [FromServices] IWebHostEnvironment ambiente)
        {
            // A placa vem do endereço: só segue no formato em que o app a grava (ABC-1D23).
            if (!Regex.IsMatch(placa ?? "", @"^[A-Z0-9]{3}-[A-Z0-9]{4}\z")) return NotFound();

            var armazem = Armazem.Para(HttpContext, ambiente);
            var ultima = armazem.Ultima(placa!);
            if (ultima == null) return NotFound();

            armazem.MarcarAviso(ultima.Id, aviso.Avisado);
            return NoContent();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
