// Importa a pasta Contexts do projeto, onde o Scaffold criou o EscolaContext.
using APIEscolaNovo.Contexts;
using EscolaApi.Interfaces;

using EscolaApi.Repositories;


// Importa os recursos do Entity Framework Core (ex.: o método UseSqlServer).
using Microsoft.EntityFrameworkCore;

// Cria o "construtor" da aplicação: lê o appsettings.json, o launchSettings.json
// e prepara a lista de serviços que a API vai usar.
var builder = WebApplication.CreateBuilder(args);

// ===== PARTE 1: REGISTRAR OS SERVIÇOS (o que a API vai ter disponível) =====

// Habilita o uso de Controllers na API (as classes da pasta Controllers).
builder.Services.AddControllers();

// Registra o EscolaContext (a "ponte" com o banco) para a API poder usá-lo.
// Sempre que alguém pedir um EscolaContext, a API entrega um pronto.
builder.Services.AddDbContext<EscolaContext>(options =>
    // Diz que o banco é SQL Server e busca a connection string chamada "Escola"
    // dentro da seção ConnectionStrings do appsettings.json.
    options.UseSqlServer(builder.Configuration.GetConnectionString("Escola")));


builder.Services.AddScoped<ICursoRepository, CursoRepository>();


// Monta a aplicação com tudo o que foi registrado acima.
// Daqui para baixo não dá mais para registrar serviços.
var app = builder.Build();

// ===== PARTE 2: O CAMINHO DE CADA REQUISIÇÃO (pipeline) =====

// Se alguém acessar pelo endereço http, a API redireciona para https (mais seguro).
app.UseHttpsRedirection();

// Verifica as permissões de acesso (vai ser usado quando tivermos login).
app.UseAuthorization();

// Liga as rotas definidas nos Controllers (ex.: api/curso).
app.MapControllers();

// Rota de TESTE: quando alguém acessar /api/cursos com GET,
// a API recebe o EscolaContext pronto (db), busca todos os registros
// da tabela Curso e devolve como uma lista em JSON.
// Apagar depois do teste: nas próximas aulas usaremos Controllers.
app.MapGet("/api/cursos", (EscolaContext db) => db.Curso.ToList());

// Liga a API e deixa ela esperando requisições (até você parar o projeto).
app.Run();