namespace Survey_Basket.API.Errors;

public static class VoteErrors
{
    public static readonly Error InvalidQuestion =
        new Error("Vote.InvalidQuestion", "One or more selected questions are not available in this poll.", StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedVote = 
        new Error("Vote.DuplicatedVote", "This user has already voted in this poll.", StatusCodes.Status409Conflict);

    
}