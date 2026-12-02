using FluentValidation;

namespace AllPhi.ProjectManager.Application.Projects.Commands.UnarchiveProject;

/// <summary>
/// Validator for the <see cref="UnarchiveProjectCommand"/>.
/// </summary>
public class UnarchiveProjectCommandValidator : AbstractValidator<UnarchiveProjectCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnarchiveProjectCommandValidator"/> class.
    /// </summary>
    public UnarchiveProjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
