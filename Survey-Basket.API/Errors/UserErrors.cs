namespace Survey_Basket.API.Errors;

public static class UserErrors
{
    public static readonly Error InvalidCredentials = 
        new("User.InvalidCredentials", "Invalid email or password.", StatusCodes.Status401Unauthorized);

    public static readonly Error DisabledUser =
        new("User.DisabledUser", "Disabled user, please contact your administrator.", StatusCodes.Status401Unauthorized);

    public static readonly Error LokedUser =
        new("User.LokedUser", "Loked user, please contact your administrator.", StatusCodes.Status401Unauthorized);

    public static readonly Error UserNotFound =
        new("User.UserNotFound", "User is not found.", StatusCodes.Status404NotFound);

    public static readonly Error InvalidJwtToken =
    new("User.InvalidJwtToken", "Invalid Jwt token.", StatusCodes.Status401Unauthorized);

    public static readonly Error InvalidRefreshToken =
        new("User.InvalidRefreshToken", "Invalid refresh token.", StatusCodes.Status401Unauthorized);

    public static readonly Error DuplicatedEmail =
        new("User.DuplicatedEmail", "Another user with the same email already exists.", StatusCodes.Status409Conflict);

    public static readonly Error EmailNotConfirmed =
        new("User.EmailNotConfirmed", "Your email is not Confirmed.", StatusCodes.Status401Unauthorized);

    public static readonly Error InvalidCode =
        new("User.InvalidCode", "Invalid code.", StatusCodes.Status401Unauthorized);

    public static readonly Error DuplicatedConfimation =
        new("User.DuplicatedConfimation", "Email already confirmed.", StatusCodes.Status400BadRequest);

    public static readonly Error InvalidRoles =
        new("User.InvalidRoles", "Invalid roles.", StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedRole =
    new("User.DuplicatedRole", "User already has this role.", StatusCodes.Status409Conflict);
}