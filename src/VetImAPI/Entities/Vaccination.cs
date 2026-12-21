namespace VetImAPI.Entities;

public class Vaccination : IEntity
{
    public int Id { get; set; }
    public DateOnly VaccinationDate { get; set; }
    public DateOnly NextVaccinationDate { get; set; }
    public string? Note { get; set; }

    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }

    public int VaccineId { get; set; }
    public Vaccine? Vaccine { get; set; }
}
