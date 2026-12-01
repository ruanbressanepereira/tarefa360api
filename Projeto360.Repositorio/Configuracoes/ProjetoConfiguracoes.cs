using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Repositorio.Configuracoes
{
    public class ProjetoConfiguracoes : IEntityTypeConfiguration<Projeto>
    {
        public void Configure(EntityTypeBuilder<Projeto> builder)
        {
            builder.ToTable("Projetos").HasKey(x => x.Id);

            builder.Property(nameof(Projeto.Id));
            builder.Property(nameof(Projeto.Nome)).IsRequired(true);
            builder.Property(nameof(Projeto.Descricao)).IsRequired(true);
            builder.Property(nameof(Projeto.Ativo)).HasColumnName("Ativo").IsRequired(true);
        }
    }
}