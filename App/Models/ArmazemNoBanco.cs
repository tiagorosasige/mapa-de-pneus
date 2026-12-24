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

        private readonly DBAccess _db;

        public ArmazemNoBanco(DBAccess db) => _db = db;

        private IMongoCollection<VisitaSalva> Medicoes => _db.GetCollection<VisitaSalva>("MapaDePneusMedicoes");
        private IMongoCollection<AvisoSalvo> Avisos => _db.GetCollection<AvisoSalvo>("MapaDePneusAvisos");

        public IReadOnlyList<VisitaSalva> Visitas() => Medicoes.Find(_ => true).ToList();

        public bool Inserir(VisitaSalva visita)
        {
            var banco = string.Join(",", Medicoes.Database.Client.Settings.Servers) + "/" + _db.GetDatabaseName();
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
            // O texto digitado é procurado como está, sem valer como expressão regular.
            var nome = new BsonRegularExpression(Regex.Escape(busca), "i");
            var filtro = Builders<DtoPessoa>.Filter;

            return Ler(filtro.And(
                filtro.Eq(p => p.Cliente, true),
                filtro.Or(filtro.Regex(p => p.NomeFantasia, nome), filtro.Regex(p => p.RazaoSocial, nome))), 10);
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

        public ISet<string> Avisados() => Avisos.Find(_ => true).ToList().Select(a => a.Id).ToHashSet();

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
