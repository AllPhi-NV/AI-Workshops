using FluentValidation;

namespace AllPhi.ProjectManager.Application.Projects.Commands.ArchiveProject;

/// <summary>
/// Validator for the <see cref="ArchiveProjectCommand"/>.
/// </summary>
public class ArchiveProjectCommandValidator : AbstractValidator<ArchiveProjectCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ArchiveProjectCommandValidator"/> class.
    /// </summary>
    public ArchiveProjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
