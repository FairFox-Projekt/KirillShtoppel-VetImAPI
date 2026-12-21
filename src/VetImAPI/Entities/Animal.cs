namespace VetImAPI.Entities;

public enum AnimalSex
{
    Male,
    Female
}

public class Animal : IEntity
{
    public int Id { get; set; }
    public string Species { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public AnimalSex Sex { get; set; }

    public int OwnerId { get; set; }
    public Owner? Owner { get; set; }

    public List<Vaccination> Vaccinations { get; set; } = new();
}
