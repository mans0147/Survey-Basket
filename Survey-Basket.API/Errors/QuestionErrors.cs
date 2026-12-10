namespace Survey_Basket.API.Errors;

public static class QuestionErrors
{
    public static readonly Error QuestionNotFound = 
        new("Question.NotFound", "Question not found with the given ID. ");

    public static readonly Error QuestionNotAvailable = 
        new("Question.NotAvailable", "The requested Question is not available. ");

    public static readonly Error DuplicatedQuestionContent =
        new("Question.DuplicatedContent", "Another question with the same content is already exists");

}