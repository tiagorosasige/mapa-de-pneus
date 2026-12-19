using System.Text.RegularExpressions;

namespace App.Models
{
    /// <summary>O que a tela de medição envia.</summary>
    public record MedicaoRecebida(
        string? Placa,
        string? PessoaId,
        string? Medida,
        int Km,
        Dictionary<string, double[]>? Pneus,
        Dictionary<string, string>? Dot)
    {
        private static readonly string[] Posicoes = { "de", "dd", "te", "td", "estepe" };

        /// <summary>Confere os dados e insere uma medição nova. Devolve o motivo quando não dá.</summary>
        public string? Gravar(IArmazem armazem)
        {
            var letras = Regex.Replace(Placa ?? "", "[^A-Za-z0-9]", "").ToUpperInvariant();
            var medida = (Medida ?? "").Trim();
            var pessoaId = PessoaId ?? "";

            if (letras.Length != 7) return "A placa tem 7 letras e números.";
            if (medida.Length is 0 or > 20) return "Informe a medida do pneu.";
            if (Km is < 1 or > 9999999) return "Informe a quilometragem.";

            // O id vem da tela: só vale se existir no cadastro.
            var noCadastro = Regex.IsMatch(pessoaId, "^([0-9a-fA-F]{24}|exemplo-[0-9]+)$")
                             && armazem.Clientes(new[] { pessoaId }).ContainsKey(pessoaId);
            if (!noCadastro) return "Escolha o cliente no cadastro.";

            if (Pneus == null || !Posicoes.All(p =>
                    Pneus.TryGetValue(p, out var mm) && mm is { Length: 3 } && mm.All(v => v is >= 0 and <= 10)))
                return "Faltam medidas de pneu.";

            var placa = $"{letras[..3]}-{letras[3..]}";
            var anterior = armazem.Visitas().Where(v => v.Placa == placa).OrderBy(v => v.Numero).LastOrDefault();

            if (anterior != null && Km < anterior.Km)
                return $"A quilometragem é menor que a anterior ({anterior.Km} km).";

            var inseriu = armazem.Inserir(new VisitaSalva
            {
                Placa = placa,
                Numero = (anterior?.Numero ?? 0) + 1,
                PessoaId = pessoaId,
                Modelo = anterior?.Modelo ?? "",
                Medida = medida,
                Dia = Relogio.Hoje.ToString("yyyy-MM-dd"),
                Km = Km,
                Pneus = Posicoes.ToDictionary(p => p, p => Pneus[p]),
                Dot = (Dot ?? new())
                    .Where(d => Posicoes.Contains(d.Key) && Regex.IsMatch(d.Value ?? "", "^[0-9]{4}$"))
                    .ToDictionary(d => d.Key, d => d.Value)
            });

            return inseriu ? null : "Outra medição deste carro foi salva agora. Confira e tente de novo.";
        }
    }
}
