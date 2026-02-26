using Lab12.IDNDev.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lab12.IDNDev.Api.Data;

internal class PessoaMapping : IEntityTypeConfiguration<Pessoa>
{
    public void Configure(EntityTypeBuilder<Pessoa> builder)
    {
        builder.HasKey(k => k.Id);

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasColumnType("varchar(60)");

        builder.Property(p => p.Email)
            .IsRequired()
            .HasColumnType("varchar(120)");

        builder.Property(p => p.Documento)
            .IsRequired()
            .HasColumnType("varchar(14)");

        builder.Property(p => p.Idade)
            .IsRequired()
            .HasColumnType("integer");
    }
}
