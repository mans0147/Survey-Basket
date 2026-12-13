namespace Survey_Basket.API.Contracts.Results;

public record PollVotesRespons(
    string Title,
    IEnumerable<VoteResponse> Votes
);