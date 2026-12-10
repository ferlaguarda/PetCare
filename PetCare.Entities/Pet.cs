namespace PetCare.Entities;

public class Pet
{
    public int PetId { get; set; }
    public int OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public DateTime? BirthDate { get; set; }
    public string OwnerName { get; set; } = string.Empty;
}