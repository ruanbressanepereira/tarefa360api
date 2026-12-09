using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
    public class HistoriaConfiguracoes : IEntityTypeConfiguration<Historia>
    {
        public void Configure(EntityTypeBuilder<Historia> builder)
        {
            builder.ToTable("Historias").HasKey(h => h.Id);

            builder.Property(h => h.Id).HasColumnName("Id").IsRequired();
            builder.Property(h => h.Nome).HasColumnName("Nome").IsRequired();
            builder.Property(h => h.Descricao).HasColumnName("Descricao").IsRequired();
            builder.Property(h => h.Estado).HasColumnName("EstadoAtual").IsRequired();
            builder.Property(h => h.ProjetoId).HasColumnName("ProjetoId").IsRequired();

            builder.HasOne(h => h.projeto).WithMany(p => p.Historias).HasForeignKey(h => h.ProjetoId);

            // Ainda não necessário:
            // builder.Property(h => h.SprintId).HasColumnName("SprintId").IsRequired();
            // builder.Property(h => h.UsuarioId).HasColumnName("UsuarioId").IsRequired();
        }
    }
}