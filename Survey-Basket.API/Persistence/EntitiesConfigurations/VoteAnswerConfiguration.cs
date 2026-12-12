namespace Survey_Basket.API.Persistence.EntitiesConfigurations;

public class VoteAnswerConfiguration : IEntityTypeConfiguration<VoteAnswer>
{
    public void Configure(EntityTypeBuilder<VoteAnswer> builder)
    {
        builder.HasIndex(t => new { t.VoteId, t.QuestionId }).IsUnique();
    }
}