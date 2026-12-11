using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
    public class TarefaConfiguracoes : IEntityTypeConfiguration<Tarefa>
    {
        public void Configure(EntityTypeBuilder<Tarefa> builder)
        {
            builder.ToTable("Tarefas");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Descricao).HasMaxLength(500).IsRequired(false);
            builder.Property(x => x.Completa).IsRequired();
            builder.Property(x => x.HistoriaId).IsRequired();
            builder.Property(x => x.SprintId).IsRequired();
            builder.Property(x => x.ProjetoId).IsRequired();
            builder.Property(x => x.UsuarioId).IsRequired();
            builder.Property(x => x.Ativo).IsRequired();

            builder
                .HasOne(t => t.Usuario)
                .WithMany(u => u.Tarefas)
                .HasForeignKey(t => t.UsuarioId);
            
            builder
                .HasOne(t => t.Projeto)
                .WithMany(p => p.Tarefas)
                .HasForeignKey(t => t.ProjetoId);

            builder
                .HasOne(t => t.Sprint)
                .WithMany(s => s.Tarefas)
                .HasForeignKey(t => t.SprintId);

            builder
                .HasOne(t => t.Historia)
                .WithMany(h => h.Tarefas)
                .HasForeignKey(t => t.HistoriaId);
        }
    }
}