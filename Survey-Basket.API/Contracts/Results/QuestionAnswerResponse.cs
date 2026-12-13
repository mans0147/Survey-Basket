namespace Survey_Basket.API.Contracts.Results;

public record QuestionAnswerResponse(
    string Question,
    string Answer
);