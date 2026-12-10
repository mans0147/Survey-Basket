namespace Survey_Basket.API.Persistence.EntitiesConfigurations;

public class AnswerConfiguration : IEntityTypeConfiguration<Answer>
{
    public void Configure(EntityTypeBuilder<Answer> builder)
    {
        builder.HasIndex(t => new { t.QuestionId, t.Content }).IsUnique();

        builder.Property(t => t.Content)
            .HasMaxLength(1500);
    }
}