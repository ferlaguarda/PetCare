namespace PetCare.Entities;

public class Owner
{
    public int OwnerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public override string ToString() => FullName;
}