using App.Models;

var falhas = 0;

void Conferir(string nome, object? esperado, object? obtido)
{
    var passou = Equals(esperado, obtido);
    if (!passou) falhas++;
    Console.WriteLine($"{(passou ? "PASSOU" : "FALHOU")}  {nome}" + (passou ? "" : $": esperado {esperado}, veio {obtido}"));
}

Dictionary<string, double[]> Pneus(double sulco) =>
    new[] { "de", "dd", "te", "td", "estepe" }.ToDictionary(p => p, _ => new[] { sulco, sulco, sulco });

var inicio = new DateTime(2026, 1, 1);
var primeira = new Medicao(inicio, 10000, Pneus(5));
var segunda = new Medicao(inicio.AddDays(100), 15000, Pneus(4));

// Uma medição: não há ritmo de desgaste, então não há data.
var uma = CalculoDePrevisao.Calcular(new[] { primeira }, "de", inicio);
Conferir("uma medição: falta a próxima", "falta-medicao", uma.Situacao);
Conferir("uma medição: sem data", null, uma.DataLimite);
Conferir("uma medição: sem km por mm", null, uma.KmPorMm);

// Duas medições: 1 mm em 5.000 km e 100 dias; faltam 2,4 mm até 1,6.
var duas = CalculoDePrevisao.Calcular(new[] { primeira, segunda }, "de", segunda.Data);
Conferir("duas medições: prevista", "prevista", duas.Situacao);
Conferir("duas medições: km por mm", 5000, duas.KmPorMm);
Conferir("duas medições: km do limite", 27000, duas.KmLimite);
Conferir("duas medições: data do limite", "2026-12-07", duas.DataLimite);

// Limite da lei: 1,6 mm já conta como vencido.
foreach (var (sulco, situacao) in new[] { (1.5, "no-limite"), (1.6, "no-limite"), (1.7, "falta-medicao") })
{
    var previsao = CalculoDePrevisao.Calcular(new[] { new Medicao(inicio, 10000, Pneus(sulco)) }, "de", inicio);
    Conferir($"pneu com {sulco} mm", situacao, previsao.Situacao);
}

// Quilometragem menor que a anterior é recusada e não grava nada.
var armazem = new ArmazemDeTeste();
string? Gravar(int km) =>
    new MedicaoRecebida("ABC1D23", "exemplo-1", "175/70 R14", km, Pneus(5), null).Gravar(armazem);

Conferir("primeira medição é aceita", null, Gravar(20000));
Conferir("km menor é recusada", "A quilometragem é menor que a anterior (20000 km).", Gravar(19999));
Conferir("km menor não grava", 1, armazem.Visitas().Count);
Conferir("km igual é aceita", null, Gravar(20000));
Conferir("a nova entra sem apagar a anterior", 2, armazem.Visitas().Count);

Console.WriteLine(falhas == 0 ? "Todos os testes passaram." : $"{falhas} teste(s) falharam.");
return falhas == 0 ? 0 : 1;

/// <summary>Guarda as medições em uma lista, com um único cliente no cadastro.</summary>
class ArmazemDeTeste : IArmazem
{
    private readonly List<VisitaSalva> visitas = new();
    private readonly ClienteErp cliente = new("exemplo-1", "Cliente de Teste", null);

    public IReadOnlyList<VisitaSalva> Visitas() => visitas.ToArray();

    public IReadOnlyList<PlacaMedida> PlacasRecentes(int maximo) =>
        visitas.GroupBy(v => v.Placa).Take(maximo).Select(g => new PlacaMedida(g.Key, g.Max(v => v.Numero))).ToArray();

    public IReadOnlyList<VisitaSalva> UltimasVisitas(IReadOnlyCollection<PlacaMedida> placas, int porPlaca) =>
        visitas.Where(v => placas.Any(p => p.Placa == v.Placa && v.Numero > p.Ultimo - porPlaca)).ToArray();

    public VisitaSalva? Ultima(string placa) => visitas.Where(v => v.Placa == placa).MaxBy(v => v.Numero);

    public bool Inserir(VisitaSalva visita)
    {
        visitas.Add(visita);
        return true;
    }

    public IReadOnlyList<ClienteErp> BuscarClientes(string busca) => new[] { cliente };

    public IReadOnlyDictionary<string, ClienteErp> Clientes(IReadOnlyCollection<string> ids) =>
        ids.Contains(cliente.Id)
            ? new Dictionary<string, ClienteErp> { [cliente.Id] = cliente }
            : new Dictionary<string, ClienteErp>();

    public ISet<string> Avisados(IReadOnlyCollection<string> visitaIds) => new HashSet<string>();

    public void MarcarAviso(string visitaId, bool avisado) { }
}
