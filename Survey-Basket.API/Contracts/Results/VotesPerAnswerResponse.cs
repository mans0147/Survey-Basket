namespace Survey_Basket.API.Contracts.Results;

public record VotesPerAnswerResponse(
    string Answer,
    int count
);