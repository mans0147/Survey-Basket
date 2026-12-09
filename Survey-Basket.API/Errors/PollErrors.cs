namespace Survey_Basket.API.Errors;

public static class PollErrors
{
    public static readonly Error PollNotFound = 
        new("Poll.NotFound", "Poll not found with the given ID. ");

    public static readonly Error PollNotAvailable = 
        new("Poll.NotAvailable", "The requested poll is not available. ");

}