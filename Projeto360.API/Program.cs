using DataAccess.Repositorio;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Projeto360.Aplicacao;
using Projeto360.Servicos.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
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
builder.Services.AddScoped<IJsonPlaceHolder, JsonPlaceHolderServico>();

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


app.MapGet("/", () => Results.Redirect("/swagger"));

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

