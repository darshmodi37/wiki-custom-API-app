using FluentValidation;
using WikiBackend.Application.DTOs;

namespace WikiBackend.Application.Validators;

public sealed class CreateWikiEntryRequestValidator : AbstractValidator<CreateWikiEntryRequest>
{
    public CreateWikiEntryRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.Content)
            .NotEmpty();

        RuleFor(x => x.Category)
            .MaximumLength(100)
            .When(x => x.Category is not null);

        RuleForEach(x => x.Tags)
            .MaximumLength(50)
            .When(x => x.Tags is not null);
    }
}
