namespace UserTasksAndChat.Features.User.GetAll
{
    public class GetAllValidation: AbstractValidator<GetAllQuery>
    {
        public GetAllValidation()
        {
            RuleFor(x => x.Offset)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Limit)
                .GreaterThanOrEqualTo(1)
                .LessThanOrEqualTo(100);

            RuleFor(x => x.Search)
                .MaximumLength(256);
        }
    }
}
