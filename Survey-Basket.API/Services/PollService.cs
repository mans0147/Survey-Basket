using Azure.Core;
using Hangfire;

namespace Survey_Basket.API.Services;

public class PollService(ApplicationDbContext context, 
    INotificationService notificationService) : IPollService
{
    private readonly ApplicationDbContext _context = context;
    private readonly INotificationService _notificationService = notificationService;

    public async Task<IEnumerable<PollResponse>> GetAllAsync(CancellationToken cancellationToken = default) => 
        await _context.Polls
            .AsNoTracking()
            .ProjectToType<PollResponse>()
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<PollResponse>> GetCurrentAsyncV1(CancellationToken cancellationToken = default) => 
        await GetCurrentPollsQuery()
        .ProjectToType<PollResponse>()
        .ToListAsync(cancellationToken);

    public async Task<IEnumerable<PollResponseV2>> GetCurrentAsyncV2(CancellationToken cancellationToken = default) =>
        await GetCurrentPollsQuery()
        .ProjectToType<PollResponseV2>()
        .ToListAsync(cancellationToken);

    public async Task<Result<PollResponse>> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        var poll = await _context.Polls.FindAsync(id, cancellationToken);

        return poll is not null 
            ? Result.Success(poll.Adapt<PollResponse>()) 
            : Result.Failure<PollResponse>(PollErrors.PollNotFound);
    }
    
    public async Task<Result<PollResponse>> AddAsync(PollRequest request, CancellationToken cancellationToken = default)
    {
        var isExistingTitle = await _context.Polls.AnyAsync(x => x.Title == request.Title, cancellationToken: cancellationToken);

        if (isExistingTitle)
           return Result.Failure<PollResponse>(PollErrors.DuplicatedPollTitle);

        var poll = request.Adapt<Poll>();

        await _context.AddAsync(poll, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(poll.Adapt<PollResponse>());
    }
    
    public async Task<Result> UpdateAsync(int id, PollRequest request, CancellationToken cancellationToken = default)
    {
        var isExistingTitle = await _context.Polls.AnyAsync(x => x.Title == request.Title && x.Id != id, cancellationToken: cancellationToken);

        if (isExistingTitle)
            return Result.Failure<PollResponse>(PollErrors.DuplicatedPollTitle);

        var currentPoll = await _context.Polls.FindAsync(id, cancellationToken);

        if (currentPoll is null)
            return Result.Failure(PollErrors.PollNotFound);
    
          currentPoll.Title = request.Title;
          currentPoll.Summary = request.Summary;
          currentPoll.StartsAt = request.StartsAt;
          currentPoll.EndsAt = request.EndsAt;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var Poll = await _context.Polls.FindAsync(id, cancellationToken);

        if (Poll is null)
            return Result.Failure(PollErrors.PollNotFound);

        _context.Remove(Poll);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
    public async Task<Result> TogglePublishStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var Poll = await _context.Polls.FindAsync(id, cancellationToken);

        if (Poll is null)
            return Result.Failure(PollErrors.PollNotFound);

        Poll.IsPublished = !Poll.IsPublished;

        await _context.SaveChangesAsync(cancellationToken);

        if (Poll.IsPublished && Poll.StartsAt == DateOnly.FromDateTime(DateTime.UtcNow))
            BackgroundJob.Enqueue(() => _notificationService.SendNewPollsNotification(Poll.Id));

        return Result.Success();
    }

    private IQueryable<Poll> GetCurrentPollsQuery()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return _context.Polls
        .Where(x => x.IsPublished && x.StartsAt <= today && x.EndsAt >= today)
        .AsNoTracking();
    }
}