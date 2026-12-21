using VetImAPI.Dtos;
using VetImAPI.Entities;

namespace VetImAPI.Mapping;

public static class MappingExtensions
{
    //Владелец
    public static OwnerResponse ToResponse(this Owner owner) =>
        new(owner.Id, owner.FullName, owner.Phone, owner.Address);

    public static void ApplyRequest(this Owner owner, OwnerRequest request)
    {
        owner.FullName = request.FullName.Trim();
        owner.Phone = request.Phone.Trim();
        owner.Address = request.Address.Trim();
    }

    //Животное
    public static AnimalResponse ToResponse(this Animal animal) =>
        new(animal.Id, animal.Species, animal.Breed, animal.Name, animal.BirthDate,
            animal.Sex, animal.OwnerId, animal.Owner?.FullName ?? string.Empty);

    public static void ApplyRequest(this Animal animal, AnimalRequest request)
    {
        animal.Species = request.Species.Trim();
        animal.Breed = request.Breed.Trim();
        animal.Name = request.Name.Trim();
        animal.BirthDate = request.BirthDate;
        animal.Sex = request.Sex;
        animal.OwnerId = request.OwnerId;
    }

    //Вакцина
    public static VaccineResponse ToResponse(this Vaccine vaccine) =>
        new(vaccine.Id, vaccine.Name, vaccine.Disease, vaccine.TargetSpecies, vaccine.ValidityDays);

    public static void ApplyRequest(this Vaccine vaccine, VaccineRequest request)
    {
        vaccine.Name = request.Name.Trim();
        vaccine.Disease = request.Disease.Trim();
        vaccine.TargetSpecies = request.TargetSpecies.Select(s => s.Trim()).ToList();
        vaccine.ValidityDays = request.ValidityDays;
    }

    //Прививка
    public static VaccinationResponse ToResponse(this Vaccination vaccination) =>
        new(vaccination.Id, vaccination.AnimalId, vaccination.Animal?.Name ?? string.Empty,
            vaccination.VaccineId, vaccination.Vaccine?.Name ?? string.Empty,
            vaccination.VaccinationDate, vaccination.NextVaccinationDate, vaccination.Note);
}
