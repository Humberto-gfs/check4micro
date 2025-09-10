using System;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;
using SessionApiMvcMySql.Models;
using Microsoft.Extensions.Logging;

namespace SessionApiMvcMySql.Services
{
    public class UsuarioRepositoryMySql : IUsuarioRepository
    {
        private readonly string _connString;
        private readonly ILogger<UsuarioRepositoryMySql> _logger;

        public UsuarioRepositoryMySql(string connString, ILogger<UsuarioRepositoryMySql> logger)
        {
            _connString = connString;
            _logger = logger;
        }

        private MySqlConnection NovaConexao() => new MySqlConnection(_connString);

        public async Task<Usuario?> ObterPorIdAsync(string id, CancellationToken ct = default)
        {
            const string sql = @"SELECT id, nome, email, ultimo_acesso
                                 FROM usuarios
                                 WHERE id = @id
                                 LIMIT 1;";

            await using var conn = NovaConexao();
            await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) return null;

            var u = new Usuario
            {
                Id = reader.GetString("id"),
                Nome = reader.GetString("nome"),
                Email = reader.GetString("email"),
                UltimoAcesso = reader.GetDateTime("ultimo_acesso")
            };
            if (u.UltimoAcesso.Kind == DateTimeKind.Unspecified)
                u.UltimoAcesso = DateTime.SpecifyKind(u.UltimoAcesso, DateTimeKind.Utc);

            return u;
        }

        public async Task AtualizarUltimoAcessoAsync(string id, DateTime ultimoAcesso, CancellationToken ct = default)
        {
            const string sql = @"UPDATE usuarios SET ultimo_acesso = @dt WHERE id = @id;";

            await using var conn = NovaConexao();
            await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@dt", ultimoAcesso);
            cmd.Parameters.AddWithValue("@id", id);

            await cmd.ExecuteNonQueryAsync(ct);
        }
    }
}
