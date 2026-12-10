namespace PetCare.Entities;

public class Veterinarian
{
    public int VeterinarianId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? LicenseNumber { get; set; }

    public override string ToString() => FullName;
}