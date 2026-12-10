using Survey_Basket.API.Contracts.Answers;

namespace Survey_Basket.API.Contracts.Questions;

public record QuestionResponse(
    int Id,
    string Content,
    IEnumerable<AnswerResponse> Answers
);