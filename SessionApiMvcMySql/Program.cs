using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using SessionApiMvcMySql.Services;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Session API (MySQL + Redis)", Version = "v1" });
});

// MVC Controllers
builder.Services.AddControllers();

// MySQL env vars
string mysqlHost = Environment.GetEnvironmentVariable("MYSQL_HOST") ?? "127.0.0.1";
int mysqlPort = int.TryParse(Environment.GetEnvironmentVariable("MYSQL_PORT"), out var p) ? p : 3306;
string mysqlDb = Environment.GetEnvironmentVariable("MYSQL_DB") ?? "ecommerce";
string mysqlUser = Environment.GetEnvironmentVariable("MYSQL_USER") ?? "root";
string mysqlPwd = Environment.GetEnvironmentVariable("MYSQL_PASSWORD") ?? "root";
string connString = $"Server={mysqlHost};Port={mysqlPort};Database={mysqlDb};User ID={mysqlUser};Password={mysqlPwd};SslMode=None;Connection Timeout=5;Default Command Timeout=5;Pooling=true;MinimumPoolSize=0;MaximumPoolSize=100;";

string redisConn = Environment.GetEnvironmentVariable("REDIS_CONN") ?? "localhost:6379";
int ttlMinutes = 15;
if (int.TryParse(Environment.GetEnvironmentVariable("SESSION_TTL_MINUTES"), out var ttlEnv) && ttlEnv > 0)
    ttlMinutes = ttlEnv;
var ttl = TimeSpan.FromMinutes(ttlMinutes);

// DI
builder.Services.AddSingleton<IUsuarioRepository>(sp =>
{
    var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<UsuarioRepositoryMySql>>();
    return new UsuarioRepositoryMySql(connString, logger);
});
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConn));
builder.Services.AddSingleton<ISessaoCache, SessaoCache>();
builder.Services.AddSingleton<SessaoService>(sp =>
{
    var cache = sp.GetRequiredService<ISessaoCache>();
    var repo = sp.GetRequiredService<IUsuarioRepository>();
    var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<SessaoService>>();
    return new SessaoService(cache, repo, logger, ttl);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
