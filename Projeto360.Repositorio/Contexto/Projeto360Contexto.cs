
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Microsoft.Extensions.Options;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Configuracoes;

public class Projeto360Contexto : DbContext
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Tarefa> Tarefas { get; set; }

    public Projeto360Contexto(DbContextOptions<Projeto360Contexto> options) : base(options)
    {
    }

    /// <summary>
    /// Configures the database (and other options) to be used at runtime.
    /// </summary>
    /// <param name="optionsBuilder">A builder used to create or modify options for the context.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=Projeto360;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UsuarioConfiguracoes());
        modelBuilder.ApplyConfiguration(new TarefaConfiguracoes());
    }
}
