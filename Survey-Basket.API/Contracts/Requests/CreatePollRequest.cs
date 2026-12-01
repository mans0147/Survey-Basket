namespace Survey_Basket.API.Contracts.Requests;

public record CreatePollRequest(
    string Title,
    string Description
    );  