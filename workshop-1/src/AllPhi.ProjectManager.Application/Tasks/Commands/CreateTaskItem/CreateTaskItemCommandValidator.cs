using FluentValidation;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.CreateTaskItem;

/// <summary>
/// Validator for the <see cref="CreateTaskItemCommand"/>.
/// </summary>
public class CreateTaskItemCommandValidator : AbstractValidator<CreateTaskItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateTaskItemCommandValidator"/> class.
    /// </summary>
    public CreateTaskItemCommandValidator()
    {
        RuleFor(x => x.ProjectId)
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
