namespace App.Models
{
    /// <summary>Um carro montado a partir das medições salvas e do cadastro do ERP.</summary>
    public record CarroMedido(
        string Placa, string Modelo, string Cliente, string? Telefone, string MedidaDoPneu, Medicao[] Medicoes,
        string PessoaId = "", string VisitaId = "");

    /// <summary>
    /// Os seis carros fictícios do modo de exemplo (DADOS_DE_EXEMPLO=1 em desenvolvimento).
    /// </summary>
    public static class DadosDeExemplo
    {
        public static bool Ligados(IWebHostEnvironment ambiente, IConfiguration configuracao) =>
            ambiente.IsDevelopment() && configuracao["DADOS_DE_EXEMPLO"] == "1";

        /// <summary>
        /// Dias entre as visitas do EXM-0A03 para os dianteiros vencerem perto do dia 15 do mês que vem,
        /// e assim a lista de retorno ter alguém no próximo mês.
        /// </summary>
        private static int IntervaloParaOProximoMes()
        {
            var hoje = Relogio.Hoje;
            var alvo = new DateTime(hoje.Year, hoje.Month, 1).AddMonths(1).AddDays(14);
            // Faltam 1,2 mm e o intervalo gastou 1,6 mm.
            return (int)Math.Round((alvo - hoje).Days * 1.6 / 1.2);
        }

        private static double[] S(double dentro, double meio, double fora) => new[] { dentro, meio, fora };

        private static Medicao Visita(int diasAtras, int km, double[] de, double[] dd, double[] te, double[] td, double[] estepe) =>
            new(Relogio.Hoje.AddDays(-diasAtras), km, new Dictionary<string, double[]>
            {
                ["de"] = de, ["dd"] = dd, ["te"] = te, ["td"] = td, ["estepe"] = estepe
            });

        /// <summary>As datas contam a partir de hoje, para o exemplo não envelhecer.</summary>
        public static CarroMedido[] Iniciais() => new[]
        {
            new CarroMedido("EXM-0A01", "Hatch prata", "Marina Exemplo", null, "175/70 R14", new[]
            {
                Visita(180, 41200, S(3.6, 3.9, 3.0), S(4.1, 4.3, 3.9), S(4.9, 5.1, 4.8), S(4.8, 5.0, 4.7), S(7.5, 7.6, 7.5)),
                Visita(0, 50100, S(1.8, 2.4, 1.4), S(2.9, 3.1, 2.6), S(4.2, 4.4, 4.1), S(4.0, 4.3, 4.0), S(7.5, 7.6, 7.5))
            }),
            // O dianteiro esquerdo gasta mais por dentro: exemplo de suspeita de alinhamento.
            new CarroMedido("EXM-0A02", "Sedã preto", "Rafael Exemplo", null, "195/55 R15", new[]
            {
                Visita(0, 18400, S(5.2, 6.0, 6.2), S(6.0, 6.3, 6.0), S(6.8, 6.9, 6.7), S(6.7, 6.8, 6.6), S(8.0, 8.0, 8.0))
            }),
            new CarroMedido("EXM-0A03", "SUV branco", "Joana Exemplo", null, "215/60 R17", new[]
            {
                Visita(IntervaloParaOProximoMes(), 65500, S(4.9, 4.4, 5.0), S(5.0, 4.5, 4.9), S(5.9, 5.5, 5.8), S(5.8, 5.4, 5.9), S(6.9, 7.0, 6.9)),
                Visita(0, 69500, S(3.8, 2.8, 3.9), S(3.9, 2.9, 3.8), S(5.1, 4.6, 5.0), S(5.0, 4.5, 5.1), S(6.9, 7.0, 6.9))
            }),
            new CarroMedido("EXM-0A04", "Picape cinza", "Carlos Exemplo", null, "265/65 R17", new[]
            {
                Visita(210, 88000, S(6.6, 6.9, 6.5), S(6.4, 6.7, 6.3), S(3.4, 4.0, 3.5), S(3.2, 3.8, 3.3), S(1.2, 1.2, 1.3)),
                Visita(0, 101000, S(5.5, 5.8, 5.4), S(5.3, 5.6, 5.2), S(1.5, 2.1, 1.6), S(1.3, 1.9, 1.4), S(1.2, 1.2, 1.3))
            }),
            new CarroMedido("EXM-0A05", "Hatch azul", "Paula Exemplo", null, "185/65 R15", new[]
            {
                Visita(0, 9800, S(7.1, 7.3, 7.0), S(7.0, 7.2, 7.0), S(7.4, 7.5, 7.4), S(7.3, 7.4, 7.3), S(2.7, 2.8, 2.7))
            }),
            new CarroMedido("EXM-0A06", "Sedã prata", "Bruno Exemplo", null, "205/55 R16", new[]
            {
                Visita(120, 33000, S(5.8, 6.0, 5.7), S(5.6, 5.9, 5.5), S(4.4, 4.6, 4.3), S(4.2, 4.5, 4.1), S(6.0, 6.1, 6.0)),
                Visita(0, 39000, S(4.8, 5.0, 4.7), S(4.6, 4.9, 4.5), S(3.6, 3.8, 3.5), S(3.4, 3.7, 3.3), S(6.0, 6.1, 6.0))
            })
        };
    }
}
