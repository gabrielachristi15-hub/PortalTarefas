using PortalTarefas.Web.Middlewares;
using PortalTarefas.Web.Models;
using Microsoft.EntityFrameworkCore;
using PortalTarefas.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using PortalTarefas.Web.Services;
using Microsoft.Extensions.Http.Resilience;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using PortalTarefas.Web.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Validação da configuração externa obrigatória
if (string.IsNullOrWhiteSpace(
    builder.Configuration.GetConnectionString("DefaultConnection")))
{
    throw new InvalidOperationException(
        "Configuração obrigatória ausente: ConnectionStrings:DefaultConnection.");
}

// Configuração de observabilidade: logs, rastreamento e métricas
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource =>
        resource.AddService(builder.Environment.ApplicationName))
    .WithLogging(logging =>
{
    logging.AddConsoleExporter();
})
    .WithTracing(tracing =>
    {
        tracing
    .AddAspNetCoreInstrumentation()
    .AddConsoleExporter();
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation()
            .AddConsoleExporter();
    });

// Serviços MVC
builder.Services.AddControllersWithViews();

// Geração da documentação OpenAPI
builder.Services.AddOpenApi();

// Contexto do banco de dados
builder.Services.AddDbContextPool<PortalTarefasDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

        // Configuração dos Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(
        "database",
        tags: new[] { "ready" });

// ASP.NET Core Identity
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.User.RequireUniqueEmail = true;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);
        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<PortalTarefasDbContext>()
    .AddDefaultTokenProviders();

// Configuração do cookie de autenticação
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "PortalTarefas.Identity";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;

    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
});

// Política baseada em claim
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EditarOutraEquipe", policy =>
    {
        policy.RequireRole("Administrador");
        policy.RequireClaim(
            "permissao",
            "editar-outra-equipe");
    });
});

// Proteção contra CSRF
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "PortalTarefas.Csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Serviço de tarefas
builder.Services.AddScoped<TarefaService>();

// Serviço da API REST
builder.Services.AddScoped<TarefasApiService>();

// Política CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PortalTarefasPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddHttpClient("Resiliencia")
    .AddStandardResilienceHandler(options =>
    {
        options.Retry.MaxRetryAttempts = 3;
        options.Retry.Delay = TimeSpan.FromSeconds(1);

        options.CircuitBreaker.FailureRatio = 0.5;
        options.CircuitBreaker.MinimumThroughput = 20;
        options.CircuitBreaker.SamplingDuration =
            TimeSpan.FromSeconds(20);
        options.CircuitBreaker.BreakDuration =
            TimeSpan.FromSeconds(5);
    });

builder.Services.AddScoped<ResilienciaService>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("teste", limiter =>
    {
        limiter.PermitLimit = 3;
        limiter.Window = TimeSpan.FromSeconds(10);
        limiter.QueueLimit = 0;
        limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});

builder.Services.AddMemoryCache();

var app = builder.Build();

// Verifica se a indisponibilidade do banco está sendo simulada
var simularBancoIndisponivel =
    app.Configuration.GetValue<bool>(
        "HealthChecks:SimularBancoIndisponivel");

// Inicializar usuários e funções do Identity
// Somente quando o banco estiver disponível
if (app.Environment.IsDevelopment() && !simularBancoIndisponivel)
{
    await IdentitySeed.InicializarAsync(
        app.Services,
        app.Configuration);
}

// Disponibilizar documentação OpenAPI somente em desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Lista temporária de tarefas para testes da API
var tarefas = new List<Tarefa>
{
    new Tarefa
    {
        Id = 1,
        Titulo = "Estudar ASP.NET Core",
        Descricao = "Estudar os conceitos de APIs.",
        Concluida = false
    },
    new Tarefa
    {
        Id = 2,
        Titulo = "Praticar SQL",
        Descricao = "Realizar consultas no banco de dados.",
        Concluida = true
    },
    new Tarefa
    {
        Id = 3,
        Titulo = "Desenvolver o projeto",
        Descricao = "Implementar os recursos do PortalTarefas.",
        Concluida = false
    }
};

// 1. Tratamento global de erros e segurança
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            mensagem = "Ocorreu um erro interno no servidor."
        });
    });
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// 2. Redirecionamento HTTPS
app.UseHttpsRedirection();

// 3. Arquivos estáticos
app.MapStaticAssets();

// 4. Roteamento
app.UseRouting();

// 5. Política CORS
app.UseCors("PortalTarefasPolicy");

// 6. Middleware personalizado
app.UseMiddleware<IdentificacaoRequisicaoMiddleware>();

// Autenticação
app.UseAuthentication();

// 7. Autorização
app.UseAuthorization();

// 8. Rotas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

    app.UseRateLimiter();

// GET: listar todas as tarefas
app.MapGet("/api/legado/tarefas", () =>
{
    return Results.Ok(tarefas);
});

// GET: buscar tarefa pelo ID
app.MapGet("/api/legado/tarefas/{id:int}", (int id) =>
{
    var tarefa = tarefas.FirstOrDefault(t => t.Id == id);

    if (tarefa == null)
    {
        return Results.NotFound(new
        {
            mensagem = "Tarefa não encontrada."
        });
    }

    return Results.Ok(tarefa);
});

// GET: filtrar tarefas pelo status de conclusão
app.MapGet("/api/legado/tarefas/filtro", (bool? concluida) =>
{
    if (concluida == null)
    {
        return Results.Ok(tarefas);
    }

    var resultado = tarefas
        .Where(t => t.Concluida == concluida)
        .ToList();

    return Results.Ok(resultado);
});

// GET: consultar tarefas com cabeçalho opcional
app.MapGet("/api/legado/tarefas/cabecalho", (HttpRequest request) =>
{
    var origem = request.Headers["X-Origem"].FirstOrDefault();

    return Results.Ok(new
    {
        mensagem = "Consulta realizada com sucesso.",
        origem = origem ?? "Não informada",
        quantidade = tarefas.Count
    });
});

// POST: cadastrar uma nova tarefa
app.MapPost("/api/legado/tarefas", (Tarefa novaTarefa) =>
{
    if (string.IsNullOrWhiteSpace(novaTarefa.Titulo))
    {
        return Results.BadRequest(new
        {
            mensagem = "O título da tarefa é obrigatório."
        });
    }

    novaTarefa.Id = tarefas.Count > 0
        ? tarefas.Max(t => t.Id) + 1
        : 1;

    tarefas.Add(novaTarefa);

    return Results.Created(
        $"/api/legado/tarefas/{novaTarefa.Id}",
        novaTarefa
    );
});

// GET: demonstrar o tratamento global de exceções
app.MapGet("/api/teste/erro", () =>
{
    throw new Exception(
        "Erro interno simulado para testar o middleware de exceções.");
});

app.MapGet("/api/comparacao/minimal", () =>
{
    return Results.Ok(new
    {
        abordagem = "Minimal API",
        mensagem = "Resposta gerada por um endpoint Minimal API.",
        sucesso = true
    });
});

// Inicialização dos dados do banco
// Somente quando o banco estiver disponível
if (!simularBancoIndisponivel)
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider
            .GetRequiredService<PortalTarefasDbContext>();

        await DbInitializer.SeedAsync(context);
    }
}

// Teste de transação e rollback
app.MapPost("/api/teste/transacao/{id:int}", async (
    int id,
    string titulo,
    bool rollback,
    TarefaService service) =>
{
    var resultado = await service.AtualizarComAuditoriaAsync(
        id,
        titulo,
        rollback
    );

    return Results.Ok(new
    {
        mensagem = resultado
            ? "Transação confirmada com sucesso."
            : "Rollback executado com sucesso.",
        tarefaId = id
    });
});

// Consultar versão atual da tarefa
app.MapGet("/api/teste/concorrencia/{id:int}", async (
    int id,
    PortalTarefasDbContext context) =>
{
    var tarefa = await context.Tarefas
        .AsNoTracking()
        .FirstOrDefaultAsync(t => t.Id == id);

    if (tarefa == null)
        return Results.NotFound();

    return Results.Ok(new
    {
        tarefa.Id,
        tarefa.Titulo,
        rowVersion = Convert.ToBase64String(tarefa.RowVersion)
    });
});

// Atualizar tarefa com controle de concorrência
app.MapPost("/api/teste/concorrencia/{id:int}", async (
    int id,
    string titulo,
    string rowVersion,
    TarefaService service) =>
{
    try
    {
        var versao = Convert.FromBase64String(rowVersion);

        await service.AtualizarComConcorrenciaAsync(
            id,
            titulo,
            versao
        );

        return Results.Ok(new
        {
            mensagem = "Tarefa atualizada com sucesso."
        });
    }
    catch (DbUpdateConcurrencyException)
    {
        return Results.Conflict(new
        {
            mensagem = "Conflito de concorrência: a tarefa foi alterada por outra operação."
        });
    }
    catch (FormatException)
    {
        return Results.BadRequest(new
        {
            mensagem = "Versão de concorrência inválida."
        });
    }
});

// Comparação entre EF Core e ADO.NET
app.MapGet("/api/teste/comparacao", async (
    string? titulo,
    TarefaService service) =>
{
    var ef = await service.ObterResumoEfAsync(titulo);
    var ado = await service.ObterResumoAdoAsync(titulo);

    return Results.Ok(new
    {
        EntityFramework = ef,
        AdoNet = ado,
        ResultadosIguais =
            ef.Total == ado.Total &&
            ef.Concluidas == ado.Concluidas &&
            ef.Pendentes == ado.Pendentes
    });
});

// Verifica se a aplicação está ativa
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

// Verifica se a aplicação está pronta e se o banco está disponível
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapControllers();

var contadorFalhas = 0;

app.MapGet("/api/resiliencia/falha", (ILogger<Program> logger) =>
{
    var tentativa = Interlocked.Increment(ref contadorFalhas);

    logger.LogWarning(
        "Tentativa de acesso ao serviço simulado: {Tentativa}",
        tentativa);

    return Results.StatusCode(503);
});

app.MapGet("/api/resiliencia/testar", async (
    ResilienciaService service) =>
{
    var resultado = await service.TestarAsync();
    return Results.Ok(resultado);
});

app.MapGet("/api/limite/teste", () =>
{
    return Results.Ok(new
    {
        mensagem = "Requisição permitida",
        horario = DateTime.Now
    });
}).RequireRateLimiting("teste");

app.MapGet("/api/cache/publico", (IMemoryCache cache) =>
{
    var resultado = cache.GetOrCreate("cache-publico", entrada =>
    {
        entrada.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);

        return new
        {
            mensagem = "Conteúdo público armazenado em cache",
            geradoEm = DateTime.Now
        };
    });

    return Results.Ok(resultado);
});

app.Run();