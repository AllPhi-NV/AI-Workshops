using FluentValidation;

namespace AllPhi.ProjectManager.Application.Projects.Commands.DeleteProject;

/// <summary>
/// Validator for the <see cref="DeleteProjectCommand"/>.
/// </summary>
public class DeleteProjectCommandValidator : AbstractValidator<DeleteProjectCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteProjectCommandValidator"/> class.
    /// </summary>
    public DeleteProjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
