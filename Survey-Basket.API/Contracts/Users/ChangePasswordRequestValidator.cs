using Survey_Basket.API.Abstractions.Consts;

namespace Survey_Basket.API.Contracts.Users;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .Matches(RegexPatterns.Password)
            .WithMessage("Password must be at least 8 characters long and contain an uppercase letter, a lowercase letter, a digit, and a special character.")
            .NotEqual(x => x.CurrentPassword)
            .WithMessage("New password cannot be same as the current password!");
    }
}