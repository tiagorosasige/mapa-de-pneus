using App.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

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

        // Os dois envios conferem o token no PedidoLegitimo, que libera só o modo de exemplo.
        [HttpPost("/api/medicoes")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> GravarMedicao(
            [FromBody] MedicaoRecebida medicao,
            [FromServices] IWebHostEnvironment ambiente,
            [FromServices] IAntiforgery antifalsificacao)
        {
            if (!await PedidoLegitimo(ambiente, antifalsificacao)) return BadRequest();

            var erro = medicao.Gravar(Armazem.Para(HttpContext, ambiente));
            return erro == null ? NoContent() : BadRequest(new { erro });
        }

        [HttpGet("/api/retorno")]
        public IActionResult ListaDeRetornos([FromServices] IWebHostEnvironment ambiente)
        {
            var armazem = Armazem.Para(HttpContext, ambiente);
            var carros = armazem.Carros();
            var avisados = armazem.Avisados();
            var visitas = carros.ToDictionary(c => c.Placa, c => c.VisitaId);
            var itens = carros
                .Select(carro => ListaDeRetorno.Montar(carro, Relogio.Hoje))
                .OfType<ItemDeRetorno>()
                .OrderBy(item => item.Periodo).ThenByDescending(item => item.Vencidos).ThenBy(item => item.Data)
                .Select(item => new { item, avisado = avisados.Contains(visitas[item.Placa]) });

            return Json(new { hoje = Relogio.Hoje.ToString("yyyy-MM-dd"), itens });
        }

        public record Aviso(bool Avisado);

        [HttpPost("/api/retorno/{placa}/aviso")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> MarcarAviso(
            string placa,
            [FromBody] Aviso aviso,
            [FromServices] IWebHostEnvironment ambiente,
            [FromServices] IAntiforgery antifalsificacao)
        {
            if (!await PedidoLegitimo(ambiente, antifalsificacao)) return BadRequest();

            var armazem = Armazem.Para(HttpContext, ambiente);
            var carro = armazem.Carros().FirstOrDefault(c => c.Placa == placa);
            if (carro == null) return NotFound();

            armazem.MarcarAviso(carro.VisitaId, aviso.Avisado);
            return NoContent();
        }

        // O modo de exemplo salva na prévia do VS Code, sem cookie, e só mexe na memória.
        // Fora dele se grava no banco, e o token antifalsificação é obrigatório.
        private async Task<bool> PedidoLegitimo(IWebHostEnvironment ambiente, IAntiforgery antifalsificacao) =>
            DadosDeExemplo.Ligados(ambiente) || await antifalsificacao.IsRequestValidAsync(HttpContext);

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
