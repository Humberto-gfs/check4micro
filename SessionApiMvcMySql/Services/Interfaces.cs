using System;
using System.Threading;
using System.Threading.Tasks;
using SessionApiMvcMySql.Models;

namespace SessionApiMvcMySql.Services
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterPorIdAsync(string id, CancellationToken ct = default);
        Task AtualizarUltimoAcessoAsync(string id, DateTime ultimoAcesso, CancellationToken ct = default);
    }

    public interface ISessaoCache
    {
        Task<Usuario?> ObterAsync(string usuarioId, CancellationToken ct = default);
        Task ArmazenarAsync(Usuario usuario, TimeSpan ttl, CancellationToken ct = default);
        Task RemoverAsync(string usuarioId, CancellationToken ct = default);
    }
}
