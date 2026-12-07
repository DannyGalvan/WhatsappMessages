using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatsappSendMessages.Entities;

namespace WhatsappSendMessages.Context.Configurations
{
    public class FlowResponseConfiguration : IEntityTypeConfiguration<FlowResponse>
    {
        public void Configure(EntityTypeBuilder<FlowResponse> entity)
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.MessageId).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ContextMessageId).HasMaxLength(500).IsRequired();
            entity.Property(e => e.FlowToken).HasMaxLength(500);
            entity.Property(e => e.WaId).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ContactName).HasMaxLength(250);
            entity.Property(e => e.ResponseJson).IsRequired();

            entity.HasIndex(e => e.MessageId).IsUnique();
            entity.HasIndex(e => e.FlowToken);
            entity.HasIndex(e => e.WaId);

            entity.HasOne(e => e.MessagesTemplate)
                .WithMany()
                .HasForeignKey(e => e.MessagesTemplateId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Answers)
                .WithOne()
                .HasForeignKey(a => a.FlowResponseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
