namespace Survey_Basket.API.Persistence.EntitiesConfigurations;

public class VoteConfiguration : IEntityTypeConfiguration<Vote>
{
    public void Configure(EntityTypeBuilder<Vote> builder)
    {
        builder.HasIndex(t => new { t.PollId, t.UserId }).IsUnique();
    }
}