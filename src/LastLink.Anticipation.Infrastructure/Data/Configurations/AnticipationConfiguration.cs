using LastLink.Anticipation.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LastLink.Anticipation.Infrastructure.Data.Configurations;

public class AnticipationConfiguration : IEntityTypeConfiguration<Domain.Entities.Anticipation>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Anticipation> builder)
    {
        builder.ToTable("anticipations");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id");

        builder.Property(a => a.CreatorId)
            .HasColumnName("creator_id")
            .IsRequired();

        builder.Property(a => a.ValorSolicitado)
            .HasColumnName("valor_solicitado")
            .IsRequired();

        builder.Property(a => a.Taxa)
            .HasColumnName("taxa")
            .IsRequired();

        builder.Property(a => a.ValorLiquido)
            .HasColumnName("valor_liquido")
            .IsRequired();

        builder.Property(a => a.DataSolicitacao)
            .HasColumnName("data_solicitacao")
            .IsRequired();

        builder.Property(a => a.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(a => new { a.CreatorId, a.Status })
            .HasDatabaseName("ix_anticipations_creator_status");
    }
}
