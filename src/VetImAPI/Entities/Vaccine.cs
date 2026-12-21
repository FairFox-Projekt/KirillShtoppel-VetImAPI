namespace VetImAPI.Entities;

public class Vaccine : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Disease { get; set; } = string.Empty;
    public List<string> TargetSpecies { get; set; } = new();
    public int ValidityDays { get; set; }

    public List<Vaccination> Vaccinations { get; set; } = new();
}
