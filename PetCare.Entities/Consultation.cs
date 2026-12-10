namespace PetCare.Entities;

public class Consultation
{
    public int ConsultationId { get; set; }
    public int PetId { get; set; }
    public int VeterinarianId { get; set; }
    public DateTime ConsultationDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string PetName { get; set; } = string.Empty;
    public string VeterinarianName { get; set; } = string.Empty;
}