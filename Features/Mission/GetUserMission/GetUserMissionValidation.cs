using FluentValidation;

namespace UserTasksAndChat.Features.Mission.GetUserMission
{
    public class GetUserMissionValidation: AbstractValidator<GetUserMissionQuery>
    {
        public GetUserMissionValidation()
        {
            RuleFor(x => x.Offset)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Limit)
                .GreaterThanOrEqualTo(1)
                .LessThanOrEqualTo(100);

            RuleFor(x => x.Tag)
                .MaximumLength(100);

            RuleFor(x => x.Completed)
                .NotEmpty();
        }
    }
}
