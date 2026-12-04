using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Extensions.Options;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Configuracoes;

public class Projeto360Contexto : DbContext
{
    public DbSet<Historia> Historias { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Tarefa> Tarefas { get; set; }
    public DbSet<Sprints> Sprints {get; set; }
    public DbSet<Projeto> Projetos { get; set; }

    public Projeto360Contexto(DbContextOptions<Projeto360Contexto> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UsuarioConfiguracoes());
        modelBuilder.ApplyConfiguration(new TarefaConfiguracoes());
        modelBuilder.ApplyConfiguration(new SprintsConfiguracoes());
        modelBuilder.ApplyConfiguration(new ProjetoConfiguracoes());
        modelBuilder.ApplyConfiguration(new HistoriaConfiguracoes());
    }
}
