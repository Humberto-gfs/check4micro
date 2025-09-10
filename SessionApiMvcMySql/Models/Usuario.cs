using System;

namespace SessionApiMvcMySql.Models
{
    public class Usuario
    {
        public string Id { get; set; } = default!;
        public string Nome { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateTime UltimoAcesso { get; set; }
    }
}
