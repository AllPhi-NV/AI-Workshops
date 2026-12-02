using FluentValidation;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.DeleteTaskItem;

/// <summary>
/// Validator for the <see cref="DeleteTaskItemCommand"/>.
/// </summary>
public class DeleteTaskItemCommandValidator : AbstractValidator<DeleteTaskItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteTaskItemCommandValidator"/> class.
    /// </summary>
    public DeleteTaskItemCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
