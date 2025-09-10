using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SessionApiMvcMySql.Models;

namespace SessionApiMvcMySql.Services
{
    public class SessaoService
    {
        private readonly ISessaoCache _cache;
        private readonly IUsuarioRepository _repo;
        private readonly ILogger<SessaoService> _logger;
        private readonly TimeSpan _ttl;

        public SessaoService(ISessaoCache cache, IUsuarioRepository repo, ILogger<SessaoService> logger, TimeSpan ttl)
        {
            _cache = cache;
            _repo = repo;
            _logger = logger;
            _ttl = ttl;
        }

        public async Task<Usuario?> ObterSessaoUsuarioAsync(string usuarioId, CancellationToken ct = default)
        {
            try
            {
                var emCache = await _cache.ObterAsync(usuarioId, ct);
                if (emCache is not null) return emCache;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao consultar Redis para {UsuarioId}. Fallback MySQL.", usuarioId);
            }

            Usuario? doBanco = null;
            try
            {
                doBanco = await _repo.ObterPorIdAsync(usuarioId, ct);
                if (doBanco is null) return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar MySQL para {UsuarioId}.", usuarioId);
                throw;
            }

            doBanco.UltimoAcesso = DateTime.UtcNow;
            try
            {
                await _repo.AtualizarUltimoAcessoAsync(usuarioId, doBanco.UltimoAcesso, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao atualizar último acesso no MySQL para {UsuarioId}.", usuarioId);
            }

            try
            {
                await _cache.ArmazenarAsync(doBanco, _ttl, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao gravar sessão no Redis para {UsuarioId}.", usuarioId);
            }

            return doBanco;
        }
    }
}
