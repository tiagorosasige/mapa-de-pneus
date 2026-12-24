using System.Globalization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using VendaERP.Core;

namespace App.Models
{
    /// <summary>O que se lê do cadastro do ERP. O app nunca grava nele.</summary>
    public record ClienteErp(string Id, string Nome, string? Telefone);

    /// <summary>Uma medição salva. É só inserida: nenhum código a altera ou apaga.</summary>
    public class VisitaSalva
    {
        [BsonId, BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        public string Placa { get; set; } = "";

        /// <summary>1, 2, 3... por placa. Não se repete, para duas gravações juntas não furarem a regra do km.</summary>
        public int Numero { get; set; }

        /// <summary>Cliente no cadastro do ERP. Nome e telefone são lidos de lá na hora de mostrar.</summary>
        public string PessoaId { get; set; } = "";

        public string Modelo { get; set; } = "";
        public string Medida { get; set; } = "";

        /// <summary>Data em Brasília, aaaa-mm-dd.</summary>
        public string Dia { get; set; } = "";

        /// <summary>Instante da gravação, em UTC.</summary>
        public DateTime GravadaEm { get; set; } = DateTime.UtcNow;

        public int Km { get; set; }
        public Dictionary<string, double[]> Pneus { get; set; } = new();
        public Dictionary<string, string>? Dot { get; set; }
    }

    /// <summary>Uma placa com o número da sua medição mais recente.</summary>
    public record PlacaMedida(string Placa, int Ultimo);

    public interface IArmazem
    {
        /// <summary>As placas medidas por último, até o máximo pedido.</summary>
        IReadOnlyList<PlacaMedida> PlacasRecentes(int maximo);

        /// <summary>As últimas medições de cada placa informada (até porPlaca de cada uma).</summary>
        IReadOnlyList<VisitaSalva> UltimasVisitas(IReadOnlyCollection<PlacaMedida> placas, int porPlaca);

        /// <summary>A medição mais recente da placa, ou nada se o carro nunca foi medido.</summary>
        VisitaSalva? Ultima(string placa);

        /// <summary>Falso quando outra gravação da mesma placa chegou antes.</summary>
        bool Inserir(VisitaSalva visita);

        IReadOnlyList<ClienteErp> BuscarClientes(string busca);
        IReadOnlyDictionary<string, ClienteErp> Clientes(IReadOnlyCollection<string> ids);

        /// <summary>Entre as medições informadas, os ids daquelas cujo cliente já foi avisado.</summary>
        ISet<string> Avisados(IReadOnlyCollection<string> visitaIds);
        void MarcarAviso(string visitaId, bool avisado);
    }

    public static class Armazem
    {
        /// <summary>No modo de exemplo o DBAccess nem é criado: nada vai ao banco.</summary>
        /// <summary>Teto das telas de carros e de retorno: os carros medidos por último.</summary>
        public const int MaximoDeCarros = 300;

        /// <summary>A previsão usa as duas medições mais recentes; as demais cobrem medições repetidas no mesmo dia.</summary>
        public const int MedicoesPorCarro = 6;

        public static IArmazem Para(HttpContext pedido, IWebHostEnvironment ambiente) =>
            DadosDeExemplo.Ligados(ambiente, pedido.RequestServices.GetRequiredService<IConfiguration>())
                ? ArmazemEmMemoria.Unico
                : new ArmazemNoBanco(pedido.RequestServices.GetRequiredService<DBAccess>());

        /// <summary>Junta as medições por placa. No mesmo dia, vale a última gravada.</summary>
        public static CarroMedido[] Carros(this IArmazem armazem)
        {
            var placas = armazem.PlacasRecentes(MaximoDeCarros);
            var porPlaca = armazem.UltimasVisitas(placas, MedicoesPorCarro)
                .GroupBy(v => v.Placa)
                .Select(grupo => grupo.OrderBy(v => v.Numero).ToArray())
                .ToArray();
            var clientes = armazem.Clientes(porPlaca.Select(v => v[^1].PessoaId).Distinct().ToArray());

            return porPlaca.Select(visitas =>
            {
                var ultima = visitas[^1];
                clientes.TryGetValue(ultima.PessoaId, out var cliente);
                var medicoes = visitas
                    .GroupBy(v => v.Dia)
                    .Select(dia => dia.Last())
                    .OrderBy(v => v.Dia)
                    .Select(v => new Medicao(
                        DateTime.ParseExact(v.Dia, "yyyy-MM-dd", CultureInfo.InvariantCulture), v.Km, v.Pneus, v.Dot))
                    .ToArray();

                return new CarroMedido(
                    ultima.Placa, ultima.Modelo, cliente?.Nome ?? "Cliente fora do cadastro", cliente?.Telefone,
                    ultima.Medida, medicoes, ultima.PessoaId, ultima.Id);
            }).OrderBy(c => c.Placa).ToArray();
        }
    }
}
