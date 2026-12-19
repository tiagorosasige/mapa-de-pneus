namespace App.Models
{
    /// <param name="Periodo">0 = neste mês (ou já vencido), 1 = no próximo, 2 = depois.</param>
    /// <param name="Vencidos">Pneus que já estão no limite.</param>
    /// <param name="Data">Primeira data prevista do período; vazia quando há pneu vencido.</param>
    public record ItemDeRetorno(
        string Placa,
        string Cliente,
        string? Telefone,
        string Medida,
        int Periodo,
        int Pneus,
        int Vencidos,
        bool IncluiEstepe,
        int MaisDepois,
        string? Data);

    public static class ListaDeRetorno
    {
        /// <summary>Um item por carro, no período do pneu que vence primeiro. Sem previsão, fica de fora.</summary>
        public static ItemDeRetorno? Montar(CarroMedido carro, DateTime hoje)
        {
            var pneus = carro.Medicoes[^1].Pneus.Keys
                .Select(posicao => new
                {
                    Posicao = posicao,
                    Previsao = CalculoDePrevisao.Calcular(carro.Medicoes, posicao, hoje)
                })
                .Where(p => p.Previsao.Situacao == "no-limite" || p.Previsao.DataLimite != null)
                .Select(p => new
                {
                    p.Posicao,
                    Vencido = p.Previsao.Situacao == "no-limite",
                    p.Previsao.DataLimite,
                    Periodo = p.Previsao.DataLimite == null ? 0 : Periodo(DateTime.Parse(p.Previsao.DataLimite), hoje)
                })
                .ToArray();

            if (pneus.Length == 0) return null;

            var periodo = pneus.Min(p => p.Periodo);
            var agora = pneus.Where(p => p.Periodo == periodo).ToArray();
            var vencidos = agora.Count(p => p.Vencido);

            return new ItemDeRetorno(
                carro.Placa,
                carro.Cliente,
                carro.Telefone,
                carro.MedidaDoPneu,
                periodo,
                agora.Length,
                vencidos,
                agora.Any(p => p.Posicao == "estepe"),
                pneus.Length - agora.Length,
                // Datas em aaaa-mm-dd se ordenam como texto.
                vencidos > 0 ? null : agora.Min(p => p.DataLimite));
        }

        private static int Periodo(DateTime data, DateTime hoje) =>
            Math.Clamp((data.Year - hoje.Year) * 12 + data.Month - hoje.Month, 0, 2);
    }
}
