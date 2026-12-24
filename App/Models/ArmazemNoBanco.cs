using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using VendaERP.Core;
using VendaERP.Core.Models;

namespace App.Models
{
    public class AvisoSalvo
    {
        /// <summary>Id da medição avisada: uma medição nova volta a ficar sem aviso.</summary>
        [BsonId]
        public string Id { get; set; } = "";

        public DateTime AvisadoEm { get; set; }
    }

    /// <summary>
    /// Banco do ERP. Grava só nas coleções próprias do Mapa de Pneus; do cadastro de pessoas, apenas lê.
    /// </summary>
    public class ArmazemNoBanco : IArmazem
    {
        /// <summary>Bancos que já têm o índice: cada licença tem o seu.</summary>
        private static readonly ConcurrentDictionary<string, bool> indicesCriados = new();

        private const int MaximoDeClientesNaBusca = 10;

        private readonly DBAccess _db;

        public ArmazemNoBanco(DBAccess db) => _db = db;

        private IMongoCollection<VisitaSalva> Medicoes => _db.GetCollection<VisitaSalva>("MapaDePneusMedicoes");
        private IMongoCollection<AvisoSalvo> Avisos => _db.GetCollection<AvisoSalvo>("MapaDePneusAvisos");

        // O agrupamento roda no banco e devolve uma linha por placa, já no limite pedido.
        public IReadOnlyList<PlacaMedida> PlacasRecentes(int maximo) =>
            Medicoes.Aggregate()
                .Group(v => v.Placa, grupo => new
                {
                    Placa = grupo.Key,
                    Ultimo = grupo.Max(v => v.Numero),
                    GravadaEm = grupo.Max(v => v.GravadaEm)
                })
                .SortByDescending(p => p.GravadaEm)
                .Limit(maximo)
                .ToList()
                .Select(p => new PlacaMedida(p.Placa, p.Ultimo))
                .ToArray();

        // Uma consulta só para todas as placas. O número da medição é sequencial por placa,
        // então as últimas de cada uma são as de número maior que (último - porPlaca).
        public IReadOnlyList<VisitaSalva> UltimasVisitas(IReadOnlyCollection<PlacaMedida> placas, int porPlaca)
        {
            if (placas.Count == 0) return Array.Empty<VisitaSalva>();

            var filtro = Builders<VisitaSalva>.Filter;
            return Medicoes
                .Find(filtro.Or(placas.Select(p => filtro.And(
                    filtro.Eq(v => v.Placa, p.Placa),
                    filtro.Gt(v => v.Numero, p.Ultimo - porPlaca)))))
                .Limit(placas.Count * porPlaca)
                .ToList();
        }

        public VisitaSalva? Ultima(string placa) =>
            Medicoes.Find(v => v.Placa == placa).SortByDescending(v => v.Numero).Limit(1).FirstOrDefault();

        public bool Inserir(VisitaSalva visita)
        {
            var banco = _db.GetDatabaseName();
            if (!indicesCriados.ContainsKey(banco))
            {
                Medicoes.Indexes.CreateOne(new CreateIndexModel<VisitaSalva>(
                    Builders<VisitaSalva>.IndexKeys.Ascending(v => v.Placa).Ascending(v => v.Numero),
                    new CreateIndexOptions { Unique = true }));
                indicesCriados[banco] = true;
            }

            try
            {
                Medicoes.InsertOne(visita);
                return true;
            }
            catch (MongoWriteException e) when (e.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                return false;
            }
        }

        public IReadOnlyList<ClienteErp> BuscarClientes(string busca)
        {
            // O BuscaTexto limita o tamanho do texto digitado e não o deixa valer como expressão regular.
            var filtro = Builders<DtoPessoa>.Filter;

            return Ler(filtro.And(
                filtro.Eq(p => p.Cliente, true),
                BuscaTexto.Filtro<DtoPessoa>(busca, p => p.NomeFantasia, p => p.RazaoSocial)), MaximoDeClientesNaBusca);
        }

        public IReadOnlyDictionary<string, ClienteErp> Clientes(IReadOnlyCollection<string> ids) =>
            Ler(Builders<DtoPessoa>.Filter.In(p => p.Id, ids), ids.Count).ToDictionary(c => c.Id);

        /// <summary>Traz do cadastro só os campos que o app usa.</summary>
        private IReadOnlyList<ClienteErp> Ler(FilterDefinition<DtoPessoa> filtro, int maximo)
        {
            if (maximo == 0) return Array.Empty<ClienteErp>();

            Expression<Func<DtoPessoa, object>>[] campos =
                { p => p.NomeFantasia, p => p.RazaoSocial, p => p.Celular, p => p.Telefone };
            var projecao = Builders<DtoPessoa>.Projection.Combine(
                campos.Select(campo => Builders<DtoPessoa>.Projection.Include(campo)));

            return _db._repositoryPessoa.Collection
                .Find(filtro)
                .Project<DtoPessoa>(projecao)
                .Limit(maximo)
                .ToList()
                .Select(p => new ClienteErp(
                    p.Id,
                    string.IsNullOrWhiteSpace(p.NomeFantasia) ? p.RazaoSocial ?? "" : p.NomeFantasia,
                    Telefone(p.Celular) ?? Telefone(p.Telefone)))
                .ToArray();
        }

        /// <summary>Só dígitos, com DDD. Sem DDD não serve para o WhatsApp.</summary>
        private static string? Telefone(string? texto)
        {
            var digitos = Regex.Replace(texto ?? "", "[^0-9]", "");
            return digitos.Length is 10 or 11 ? digitos : null;
        }

        public ISet<string> Avisados(IReadOnlyCollection<string> visitaIds)
        {
            if (visitaIds.Count == 0) return new HashSet<string>();

            return Avisos.Find(Builders<AvisoSalvo>.Filter.In(a => a.Id, visitaIds))
                .Project(a => a.Id)
                .Limit(visitaIds.Count)
                .ToList()
                .ToHashSet();
        }

        public void MarcarAviso(string visitaId, bool avisado)
        {
            if (avisado)
                Avisos.ReplaceOne(
                    a => a.Id == visitaId,
                    new AvisoSalvo { Id = visitaId, AvisadoEm = DateTime.UtcNow },
                    new ReplaceOptions { IsUpsert = true });
            else
                Avisos.DeleteOne(a => a.Id == visitaId);
        }
    }
}
