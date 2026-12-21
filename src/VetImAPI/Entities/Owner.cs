namespace VetImAPI.Entities;

public class Owner : IEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public List<Animal> Animals { get; set; } = new();
}
