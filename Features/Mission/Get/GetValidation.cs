using FluentValidation;

namespace UserTasksAndChat.Features.Mission.Get
{
    public class GetValidation: AbstractValidator<GetQuery>
    {
        public GetValidation()
        {
            RuleFor(x => x.MissionId)
                .NotEmpty();
        }
    }
}
