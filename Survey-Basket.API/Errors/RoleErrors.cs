namespace Survey_Basket.API.Errors;

public static class RoleErrors
{
    public static readonly Error RoleNotFound = 
        new("Role.RoleNotFound", "Role is not found!", StatusCodes.Status404NotFound);

    public static readonly Error DuplicatedRole =
        new("Role.DuplicatedRole", "Another role with the same name already exists!", StatusCodes.Status409Conflict);

    public static readonly Error InvalidPermissions =
        new("Role.InvalidPermissions", "Invalid permissions.", StatusCodes.Status400BadRequest);

    //public static readonly Error DuplicatedEmail =
    //    new("User.DuplicatedEmail", "Another user the same email already exists.", StatusCodes.Status409Conflict);

    //public static readonly Error EmailNotConfirmed =
    //    new("User.EmailNotConfirmed", "Your email is not Confirmed.", StatusCodes.Status401Unauthorized);

    //public static readonly Error InvalidCode =
    //    new("User.InvalidCode", "Invalid code.", StatusCodes.Status401Unauthorized);

    //public static readonly Error DuplicatedConfimation =
    //    new("User.DuplicatedConfimation", "Email already confirmed.", StatusCodes.Status400BadRequest);
}