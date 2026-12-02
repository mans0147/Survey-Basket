namespace Survey_Basket.API.Persistence.EntitiesConfigurations;

public class PollConfiguration : IEntityTypeConfiguration<Poll>
{
    public void Configure(EntityTypeBuilder<Poll> builder)
    {
        builder.HasIndex(t => t.Title).IsUnique();

        builder.Property(t => t.Title)
            .HasMaxLength(100);

        builder.Property(t => t.Summary)
            .HasMaxLength(1500);
    }
}
