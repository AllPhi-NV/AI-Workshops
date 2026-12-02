using FluentValidation;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.CompleteTaskItem;

/// <summary>
/// Validator for the <see cref="CompleteTaskItemCommand"/>.
/// </summary>
public class CompleteTaskItemCommandValidator : AbstractValidator<CompleteTaskItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteTaskItemCommandValidator"/> class.
    /// </summary>
    public CompleteTaskItemCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.CompletionNote)
            .MaximumLength(2000);
    }
}
