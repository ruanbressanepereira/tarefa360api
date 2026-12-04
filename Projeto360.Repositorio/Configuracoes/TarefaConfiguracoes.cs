using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
    public class TarefaConfiguracoes : IEntityTypeConfiguration<Tarefa>
    {
        public void Configure(EntityTypeBuilder<Tarefa> builder)
        {
            builder.ToTable("Tarefas").HasKey(x => x.ID);

            builder.Property(nameof(Tarefa.ID));
            builder.Property(nameof(Tarefa.Nome)).IsRequired(true);
            builder.Property(nameof(Tarefa.Completa)).IsRequired(true);
            builder.Property(nameof(Tarefa.DataConclusao)).HasColumnType("date").IsRequired(false);
            builder.Property(nameof(Tarefa.Ativo)).IsRequired(true);

            builder
                .HasOne(t => t.Usuario)
                .WithMany(u => u.Tarefas)
                .HasForeignKey(t => t.UsuarioID);

            
        }
    }
}