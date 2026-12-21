using FluentValidation;
using VetImAPI.Dtos;

namespace VetImAPI.Validators;

public class OwnerRequestValidator : AbstractValidator<OwnerRequest>
{
    public OwnerRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30)
            .Matches(@"^\+?[0-9\s\-()]{5,30}$").WithMessage("Телефон должен содержать только цифры, пробелы, скобки и дефис.");
        RuleFor(x => x.Address).NotEmpty().MaximumLength(300);
    }
}

public class AnimalRequestValidator : AbstractValidator<AnimalRequest>
{
    public AnimalRequestValidator()
    {
        RuleFor(x => x.Species).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Breed).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BirthDate).NotEqual(default(DateOnly)).WithMessage("Укажите дату рождения.");
        RuleFor(x => x.Sex).IsInEnum();
        RuleFor(x => x.OwnerId).GreaterThan(0);
    }
}

public class VaccineRequestValidator : AbstractValidator<VaccineRequest>
{
    public VaccineRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Disease).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TargetSpecies).NotEmpty().WithMessage("Укажите хотя бы один вид животных.");
        RuleForEach(x => x.TargetSpecies).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ValidityDays).InclusiveBetween(1, 3650);
    }
}

public class VaccinationRequestValidator : AbstractValidator<VaccinationRequest>
{
    public VaccinationRequestValidator()
    {
        RuleFor(x => x.AnimalId).GreaterThan(0);
        RuleFor(x => x.VaccineId).GreaterThan(0);
        RuleFor(x => x.VaccinationDate).NotEqual(default(DateOnly)).WithMessage("Укажите дату прививки.");
        RuleFor(x => x.Note).MaximumLength(500);
    }
}
