namespace Survey_Basket.API.Contracts.Results;

public record VotesPerQuestionPesponse(
    string Question,
    IEnumerable<VotesPerAnswerResponse> SelectedAnswers
);