using FluentValidation;

using GH.Application.DTOs.Events;

namespace GH.Application.Validators;

public class EventCreateDtoValidator : AbstractValidator<EventCreateRequest>
{
    public EventCreateDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Başlık zorunludur.")
            .MaximumLength(200).WithMessage("Başlık en fazla 200 karakter olmalıdır.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Tarih zorunludur.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Yer bilgisi zorunludur.")
            .MaximumLength(200).WithMessage("Yer bilgisi en fazla 200 karakter olmalıdır.");

        RuleFor(x => x.Details)
            .MaximumLength(2000).WithMessage("Ayrıntılar en fazla 2000 karakter olmalıdır.");
    }
}
