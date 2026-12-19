namespace App.Models
{
    /// <summary>Modo de exemplo: tudo na memória, inclusive um cadastro fictício. Some ao reiniciar.</summary>
    public class ArmazemEmMemoria : IArmazem
    {
        public static readonly ArmazemEmMemoria Unico = new();

        private readonly object trava = new();
        private readonly List<ClienteErp> cadastro = new();
        private readonly List<VisitaSalva> visitas = new();
        private readonly HashSet<string> avisados = new();

        private ArmazemEmMemoria()
        {
            foreach (var carro in DadosDeExemplo.Iniciais())
            {
                var cliente = new ClienteErp($"exemplo-{cadastro.Count + 1}", carro.Cliente, carro.Telefone);
                cadastro.Add(cliente);

                visitas.AddRange(carro.Medicoes.Select((medicao, i) => new VisitaSalva
                {
                    Placa = carro.Placa,
                    Numero = i + 1,
                    PessoaId = cliente.Id,
                    Modelo = carro.Modelo,
                    Medida = carro.MedidaDoPneu,
                    Dia = medicao.Data.ToString("yyyy-MM-dd"),
                    Km = medicao.Km,
                    Pneus = medicao.Pneus
                }));
            }

            // Dois clientes sem carro medido, para testar um carro novo.
            cadastro.Add(new ClienteErp("exemplo-7", "Lucas Exemplo", null));
            cadastro.Add(new ClienteErp("exemplo-8", "Sofia Exemplo", null));
        }

        public IReadOnlyList<VisitaSalva> Visitas()
        {
            lock (trava) return visitas.ToArray();
        }

        public bool Inserir(VisitaSalva visita)
        {
            lock (trava)
            {
                if (visitas.Any(v => v.Placa == visita.Placa && v.Numero == visita.Numero)) return false;
                visitas.Add(visita);
                return true;
            }
        }

        public IReadOnlyList<ClienteErp> BuscarClientes(string busca) =>
            cadastro.Where(c => c.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase)).Take(10).ToArray();

        public IReadOnlyDictionary<string, ClienteErp> Clientes(IReadOnlyCollection<string> ids) =>
            cadastro.Where(c => ids.Contains(c.Id)).ToDictionary(c => c.Id);

        public ISet<string> Avisados()
        {
            lock (trava) return avisados.ToHashSet();
        }

        public void MarcarAviso(string visitaId, bool avisado)
        {
            lock (trava)
            {
                if (avisado) avisados.Add(visitaId);
                else avisados.Remove(visitaId);
            }
        }
    }
}
