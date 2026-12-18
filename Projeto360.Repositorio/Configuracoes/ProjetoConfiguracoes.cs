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
            builder.Property(nameof(Projeto.Nome)).HasMaxLength(100).IsRequired(true);
            builder.Property(nameof(Projeto.Descricao)).HasMaxLength(300);
            builder.Property(nameof(Projeto.Ativo)).HasColumnName("Ativo").IsRequired(true);
            builder.Property(nameof(Projeto.UsuarioId)).HasColumnName("UsuarioId").IsRequired(true);

            builder
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Projetos)
                .HasForeignKey(p => p.UsuarioId);
            builder
                .HasMany(p => p.Usuarios)
                .WithMany(u => u.ProjetosParticipados)
                .UsingEntity(j => j.ToTable("ProjetoUsuarios"));
        }
    }
}