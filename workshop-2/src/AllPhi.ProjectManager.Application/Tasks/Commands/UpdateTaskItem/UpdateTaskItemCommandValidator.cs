using FluentValidation;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.UpdateTaskItem;

/// <summary>
/// Validator for the <see cref="UpdateTaskItemCommand"/>.
/// </summary>
public class UpdateTaskItemCommandValidator : AbstractValidator<UpdateTaskItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskItemCommandValidator"/> class.
    /// </summary>
    public UpdateTaskItemCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000);

        RuleFor(x => x.AssignedTo)
            .MaximumLength(200);
    }
}
