namespace UserTasksAndChat.Features.User.Update
{
    public class UpdateValidation: AbstractValidator<UpdateCommand>
    {
        public UpdateValidation() 
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.FirstName)
                .MaximumLength(50);

            RuleFor(x => x.LastName)
                .MaximumLength(50);

            RuleFor(x => x.Permissions)
                .NotEmpty()
                .Must(p => p.Contains(UserPermission.User))
                .WithMessage("User has to contain at least role User.");
        }
    }
}
