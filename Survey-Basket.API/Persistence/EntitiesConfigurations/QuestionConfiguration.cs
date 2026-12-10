namespace Survey_Basket.API.Persistence.EntitiesConfigurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.HasIndex(t => new { t.PollId, t.Content }).IsUnique();

        builder.Property(t => t.Content)
            .HasMaxLength(1500);
    }
}