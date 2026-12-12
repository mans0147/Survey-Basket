namespace Survey_Basket.API.Errors;

public static class PollErrors
{
    public static readonly Error PollNotFound = 
        new("Poll.NotFound", "Poll not found with the given ID. ", StatusCodes.Status404NotFound);

    public static readonly Error PollNotAvailable = 
        new("Poll.NotAvailable", "The requested poll is not available. ", StatusCodes.Status404NotFound);

    public static readonly Error DuplicatedPollTitle =
        new("Poll.DuplicatedTitle", "Another poll with the same title is already exists", StatusCodes.Status409Conflict);

}