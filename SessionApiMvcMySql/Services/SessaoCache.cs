using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SessionApiMvcMySql.Models;
using StackExchange.Redis;

namespace SessionApiMvcMySql.Services
{
    public class SessaoCache : ISessaoCache
    {
        private readonly IDatabase _db;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        public SessaoCache(IConnectionMultiplexer multiplexer)
        {
            _db = multiplexer.GetDatabase();
        }

        private static string Key(string usuarioId) => $"sessao:usuario:{usuarioId}";

        public async Task<Usuario?> ObterAsync(string usuarioId, CancellationToken ct = default)
        {
            var valor = await _db.StringGetAsync(Key(usuarioId));
            if (valor.IsNullOrEmpty) return null;

            try
            {
                return JsonSerializer.Deserialize<Usuario>(valor!, _jsonOptions);
            }
            catch
            {
                _ = _db.KeyDeleteAsync(Key(usuarioId));
                return null;
            }
        }

        public async Task ArmazenarAsync(Usuario usuario, TimeSpan ttl, CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(usuario, _jsonOptions);
            await _db.StringSetAsync(Key(usuario.Id), json, ttl, When.Always, CommandFlags.FireAndForget);
        }

        public async Task RemoverAsync(string usuarioId, CancellationToken ct = default)
        {
            await _db.KeyDeleteAsync(Key(usuarioId));
        }
    }
}
