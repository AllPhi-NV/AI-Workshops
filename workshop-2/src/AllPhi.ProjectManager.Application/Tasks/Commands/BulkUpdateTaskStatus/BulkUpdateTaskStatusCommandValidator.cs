using FluentValidation;

namespace AllPhi.ProjectManager.Application.Tasks.Commands.BulkUpdateTaskStatus;

/// <summary>
/// Validator for the <see cref="BulkUpdateTaskStatusCommand"/>.
/// </summary>
public class BulkUpdateTaskStatusCommandValidator : AbstractValidator<BulkUpdateTaskStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BulkUpdateTaskStatusCommandValidator"/> class.
    /// </summary>
    public BulkUpdateTaskStatusCommandValidator()
    {
        RuleFor(x => x.TaskIds)
            .NotEmpty()
            .Must(ids => ids.Count <= 100)
            .WithMessage("Cannot update more than 100 tasks in a single request.");

        RuleFor(x => x.NewStatus).IsInEnum();
    }
}
