using FluentValidation;
using UserTasksAndChat.Common.Mission;

namespace UserTasksAndChat.Features.Mission.Create
{
    public class UpdateValidation : AbstractValidator<CreateCommand>
    {
        public UpdateValidation()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MinimumLength(10)
                .MaximumLength(2000);

            RuleFor(x => x.Deadline)
                .Must(d => !d.HasValue || d.Value > DateTime.UtcNow)
                .WithMessage("Deadline has to be in the future");

            RuleForEach(x => x.Files).ChildRules(file =>
            {
                file.RuleFor(f => f.TempPath)
                    .NotEmpty()
                    .Must(path =>
                    {
                        if (!File.Exists(path)) return false;
                        var info = new FileInfo(path);
                        return info.Length <= 30 * 1024 * 1024; // 30MB
                    })
                    .WithMessage(f => $"Temp file {f.TempPath} is too big to be uploaded.");

                file.RuleFor(f => f.Filename)
                    .NotEmpty()
                    .MaximumLength(255);
            });

            RuleFor(x => x.Users)
                .NotEmpty().WithMessage("Mission must have at least one user assigned.")
                .Must(users =>
                {
                    int authors = users.Count(u => u.Type == MissionUserType.Author);
                    int solvers = users.Count(u => u.Type == MissionUserType.Solver);
                    int solvingAuthors = users.Count(u => u.Type == MissionUserType.SolvingAuthor);

                    return (authors, solvers, solvingAuthors) switch
                    {
                        (0, 0, 1) => true,  // SolvingAuthor (Author + Solver)
                        (1, 1, 0) => true,  // Author, Solver
                        (1, 0, 0) => true,  // Author only, Solver empty
                        _ => false  // Invalid combinations (multiple authors, etc.)
                    };
                })
                .WithMessage("Invalid role combination. Max one Author and one Solver is allowed.");

            RuleFor(x => x.Tags)
                .Must(x => x.Length <= 5)
                .WithMessage("Maximum of 5 tags is allowed.");

            RuleForEach(x => x.Tags)
                .MaximumLength(32)
                .MinimumLength(3);

        }
    }
}
