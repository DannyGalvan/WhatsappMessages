using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatsappSendMessages.Entities;

namespace WhatsappSendMessages.Context.Configurations
{
    public class FlowResponseAnswerConfiguration : IEntityTypeConfiguration<FlowResponseAnswer>
    {
        public void Configure(EntityTypeBuilder<FlowResponseAnswer> entity)
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FieldName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Value).IsRequired();
        }
    }
}
