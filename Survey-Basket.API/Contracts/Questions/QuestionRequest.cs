namespace Survey_Basket.API.Contracts.Questions;

public record QuestionRequest(
    string Content,
    List<string> Answers
);