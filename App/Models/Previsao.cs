namespace App.Models
{
    /// <summary>Uma visita do carro. Cada pneu tem o sulco em três pontos: dentro, meio e fora.</summary>
    public record Medicao(
        DateTime Data, int Km, Dictionary<string, double[]> Pneus, Dictionary<string, string>? Dot = null);

    public record PontoMedido(string Data, int Km, double Sulco);

    /// <param name="Situacao">prevista, falta-medicao, no-limite ou sem-previsao.</param>
    /// <param name="Ponto">Parte do pneu que chega primeiro ao limite.</param>
    public record Previsao(
        string Situacao,
        string Mensagem,
        PontoMedido[] Medidos,
        string? Ponto = null,
        int? KmPorMm = null,
        int? KmLimite = null,
        string? DataLimite = null);

    public static class CalculoDePrevisao
    {
        /// <summary>Limite legal do sulco (TWI), em milímetros.</summary>
        public const double SulcoLimite = 1.6;

        /// <summary>Abaixo disto a diferença se confunde com o erro de medição.</summary>
        private const double DesgasteMinimo = 0.2;

        private static readonly string[] Pontos = { "dentro", "meio", "fora" };

        /// <summary>Prevê um pneu com as duas medições mais recentes do carro.</summary>
        public static Previsao Calcular(IEnumerable<Medicao> medicoes, string posicao, DateTime hoje)
        {
            var ordem = medicoes.OrderBy(m => m.Data).TakeLast(2).ToArray();
            var ultima = ordem[^1];
            var atual = ultima.Pneus[posicao];
            var piores = ordem.Select(m => Medido(m, m.Pneus[posicao].Min())).ToArray();

            if (atual.Min() <= SulcoLimite)
                return new Previsao("no-limite", "Já está no limite da lei. Trocar agora.", piores);

            if (ordem.Length < 2)
                return new Previsao("falta-medicao", "Falta a próxima medição para prever.", piores);

            var anterior = ordem[0];
            var antes = anterior.Pneus[posicao];
            var km = ultima.Km - anterior.Km;
            var dias = (ultima.Data.Date - anterior.Data.Date).TotalDays;

            if (km <= 0 || dias < 1)
                return new Previsao("sem-previsao",
                    "A segunda medição precisa ser em outro dia e com mais quilômetros.", piores);

            if (atual.Min() - antes.Min() > 0.5)
                return new Previsao("falta-medicao",
                    "O sulco aumentou, parece pneu trocado. Falta a próxima medição.", piores);

            // Cada ponto gasta no seu ritmo: vale o que chega primeiro ao limite.
            var primeiro = Enumerable.Range(0, Pontos.Length)
                .Select(i => new { Indice = i, Gasto = Math.Round(antes[i] - atual[i], 2) })
                .Where(p => p.Gasto >= DesgasteMinimo)
                .Select(p => new
                {
                    p.Indice,
                    KmPorMm = km / p.Gasto,
                    KmRestantes = (atual[p.Indice] - SulcoLimite) * (km / p.Gasto)
                })
                .OrderBy(p => p.KmRestantes)
                .FirstOrDefault();

            if (primeiro == null)
                return new Previsao("sem-previsao",
                    "Desgaste pequeno demais entre as duas medições para prever.", piores);

            var data = ultima.Data.Date.AddDays(Math.Floor(primeiro.KmRestantes / (km / dias)));
            var mensagem = data < hoje.Date
                ? "Pela conta, já chegou ao limite. Medir de novo."
                : "Chega ao limite da lei na data prevista.";

            return new Previsao(
                "prevista",
                mensagem,
                ordem.Select(m => Medido(m, m.Pneus[posicao][primeiro.Indice])).ToArray(),
                Pontos[primeiro.Indice],
                (int)Math.Round(primeiro.KmPorMm),
                ultima.Km + (int)Math.Round(primeiro.KmRestantes),
                Texto(data));
        }

        private static PontoMedido Medido(Medicao medicao, double sulco) =>
            new(Texto(medicao.Data), medicao.Km, sulco);

        private static string Texto(DateTime data) => data.ToString("yyyy-MM-dd");
    }
}
