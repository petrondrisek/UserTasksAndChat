namespace UserTasksAndChat.Features.User.ChangePassword
{
    public class ChangePasswordValidation: AbstractValidator<ChangePasswordCommand> 
    {
        public ChangePasswordValidation()
        {
            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .MaximumLength(256)
                .MinimumLength(8)
                .Must(p => p.Any(char.IsDigit))
                .WithMessage("Password has to contains at least one number")
                .Must(p => p.Any(c => "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~".Contains(c)))
                .WithMessage("Password has to contains at least one special character.");

            RuleFor(x => x.NewPasswordRepeat)
                .NotEmpty()
                .Equal(x => x.NewPassword)
                .WithMessage("Password confirm failed. Passwords don't match.");
        }
    }
}
