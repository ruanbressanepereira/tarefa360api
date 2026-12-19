using DataAccess.Repositorio;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Projeto360.Aplicacao;
using Projeto360.Dominio.Entidades;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ILoginAplicacao, LoginAplicacao>();
builder.Services.AddScoped<IHistoriaAplicacao, HistoriaAplicacao>();
builder.Services.AddScoped<IUsuarioAplicacao, UsuarioAplicacao>();
builder.Services.AddScoped<ITarefaAplicacao, TarefaAplicacao>();
builder.Services.AddScoped<ISprintsAplicacao, SprintsAplicacao>();
builder.Services.AddScoped<IProjetoAplicacao, ProjetoAplicacao>();


//Adicione as interfaces de banco de dados
builder.Services.AddScoped<IHistoriaRepositorio, HistoriaRepositorio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<ITarefaRepositorio, TarefaRepositorio>();
builder.Services.AddScoped<ISprintsRepositorio, SprintRepositorio>();
builder.Services.AddScoped<IProjetoRepositorio, ProjetoRepositorio>();


//Adicione os serviços


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
     {
         builder.WithOrigins("http://localhost:3000")
             .SetIsOriginAllowedToAllowWildcardSubdomains()
             .AllowAnyHeader()
             .AllowAnyMethod();
     });
});


builder.Services.AddControllers();

//Adicionar o serviço de banco de dados
builder.Services.AddDbContext<Projeto360Contexto>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<Projeto360Contexto>();
    context.Database.Migrate();
<<<<<<< HEAD

    if (!context.Usuarios.Any())
    {
        context.Usuarios.Add(new Usuario
        {
            Nome = "Ricardo Dos Santos Silva",
            Email = "ricardodossantossilva2008@gmail.com",
            Senha = "rica2008",
            TipoUsuario = Projeto360.Dominio.Enumeradores.TiposUsuario.Desenvolvedor
        });
        context.Usuarios.Add(new Usuario
        {
            Nome = "João Pedro",
            Email = "joaopedro@gmail.com",
            Senha = "120309",
            TipoUsuario = Projeto360.Dominio.Enumeradores.TiposUsuario.Desenvolvedor
        });
        context.Usuarios.Add(new Usuario
        {
            Nome = "Ruan Pereira",
            Email = "ruanpereira@gmail.com",
            Senha = "ruan00"
        });
        context.SaveChanges();
    }
    if (!context.Projetos.Any())
    {
        context.Projetos.Add(new Projeto
        {
            Nome = "Tarefa360",
            Descricao = "Sistema complexo SCRUM"
        });
        context.SaveChanges();
    }
    if (!context.Sprints.Any())
    {
        context.Sprints.Add(new Sprints
        {
            Nome = "Sprint 1",
            DataInicio = DateTime.Now,
            DataFim = DateTime.Now.AddDays(7),
            ProjetoId = 1
        });
        context.SaveChanges();
    }
    if (!context.Historias.Any())
    {
        context.Historias.Add(new Historia
        {
            Nome = "Criar pagina de usuarios",
            ProjetoId = 1,
            Descricao = "Criar pagina de usuarios, incluindo login, lista de usuarios, perfis e etc"
        });
        context.SaveChanges();
    }
    if (!context.Tarefas.Any())
    {
        context.Tarefas.Add(new Tarefa
        {
            Nome = "Criar tela de listagem de usuarios",
            ProjetoId = 1,
            HistoriaId = 1,
            SprintId = 1,
            Descricao = "Criar tela responsiva e com demonstração das tabelas de usuarios, alem de botão de editar e remover",
            Tipo = Projeto360.Dominio.Enumeradores.TipoTarefa.Desenvolvimento,
            UsuarioId = 1
        });
        context.SaveChanges();
    }

=======
>>>>>>> 3b56034ab8f4c5975e99f34a35683838005f1a0d
}




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

// app.UseHttpsRedirection();

// app.UseAuthorization();

app.UseCors();

app.MapControllers();

app.Run();

