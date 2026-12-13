namespace Survey_Basket.API.Services;

public interface IResultService
{
    Task<Result<PollVotesRespons>> GetPollVotesAsync(int pollId, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<VotesPerDayResponse>>> GetVotesPerDayAsync(int pollId, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<VotesPerQuestionPesponse>>> GetVotesPerQuestionAsync(int pollId, CancellationToken cancellationToken = default);
}