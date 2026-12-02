using FluentValidation;

namespace AllPhi.ProjectManager.Application.Comments.Commands.AddComment;

/// <summary>
/// Validator for the <see cref="AddCommentCommand"/>.
/// </summary>
public class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddCommentCommandValidator"/> class.
    /// </summary>
    public AddCommentCommandValidator()
    {
        RuleFor(x => x.TaskItemId)
            .NotEmpty();

        RuleFor(x => x.Author)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(2000);
    }
}
