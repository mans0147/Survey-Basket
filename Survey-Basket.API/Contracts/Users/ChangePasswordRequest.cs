namespace Survey_Basket.API.Contracts.Users;

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);