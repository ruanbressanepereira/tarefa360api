using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
    public class SprintsConfiguracoes : IEntityTypeConfiguration<Sprints>
    {
        public void Configure(EntityTypeBuilder<Sprints> builder)
        {
            builder.ToTable("Sprints").HasKey(x => x.Id);

            builder.Property(nameof(Sprints.Id));
            builder.Property(nameof(Sprints.Nome)).IsRequired(true).HasMaxLength(150);
            builder.Property(nameof(Sprints.DataInicio)).IsRequired(true);
            builder.Property(nameof(Sprints.DataFim)).IsRequired(true);
            builder.Property(nameof(Sprints.Ativo)).IsRequired(true);

            builder
                .HasOne(s => s.Projetos)
                .WithMany(p => p.Sprints)
                .HasForeignKey(s => s.ProjetoId);
        }
    }
}