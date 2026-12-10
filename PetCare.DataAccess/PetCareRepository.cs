using Microsoft.Data.SqlClient;
using System.Data;
using PetCare.Entities;

namespace PetCare.DataAccess;

public class PetCareRepository
{
    public List<Owner> GetOwners()
    {
        var result = new List<Owner>();
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(
            "SELECT OwnerId, FullName, Phone, Email, Address FROM dbo.Owners ORDER BY FullName", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Owner
            {
                OwnerId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = ReadNullableString(reader, 2),
                Email = ReadNullableString(reader, 3),
                Address = ReadNullableString(reader, 4)
            });
        }
        return result;
    }

    public void SaveOwner(Owner owner)
    {
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(owner.OwnerId == 0
            ? "INSERT INTO dbo.Owners (FullName, Phone, Email, Address) VALUES (@FullName, @Phone, @Email, @Address)"
            : "UPDATE dbo.Owners SET FullName=@FullName, Phone=@Phone, Email=@Email, Address=@Address WHERE OwnerId=@OwnerId", connection);
        AddText(command, "@FullName", 150, owner.FullName);
        AddText(command, "@Phone", 40, owner.Phone);
        AddText(command, "@Email", 150, owner.Email);
        AddText(command, "@Address", 200, owner.Address);
        if (owner.OwnerId != 0) command.Parameters.Add("@OwnerId", SqlDbType.Int).Value = owner.OwnerId;
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeleteOwner(int ownerId) => ExecuteDelete("DELETE FROM dbo.Owners WHERE OwnerId=@Id", ownerId);

    public List<Veterinarian> GetVeterinarians()
    {
        var result = new List<Veterinarian>();
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(
            "SELECT VeterinarianId, FullName, Phone, Email, LicenseNumber FROM dbo.Veterinarians ORDER BY FullName", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Veterinarian
            {
                VeterinarianId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = ReadNullableString(reader, 2),
                Email = ReadNullableString(reader, 3),
                LicenseNumber = ReadNullableString(reader, 4)
            });
        }
        return result;
    }

    public void SaveVeterinarian(Veterinarian veterinarian)
    {
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(veterinarian.VeterinarianId == 0
            ? "INSERT INTO dbo.Veterinarians (FullName, Phone, Email, LicenseNumber) VALUES (@FullName, @Phone, @Email, @LicenseNumber)"
            : "UPDATE dbo.Veterinarians SET FullName=@FullName, Phone=@Phone, Email=@Email, LicenseNumber=@LicenseNumber WHERE VeterinarianId=@VeterinarianId", connection);
        AddText(command, "@FullName", 150, veterinarian.FullName);
        AddText(command, "@Phone", 40, veterinarian.Phone);
        AddText(command, "@Email", 150, veterinarian.Email);
        AddText(command, "@LicenseNumber", 60, veterinarian.LicenseNumber);
        if (veterinarian.VeterinarianId != 0)
            command.Parameters.Add("@VeterinarianId", SqlDbType.Int).Value = veterinarian.VeterinarianId;
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeleteVeterinarian(int veterinarianId) =>
        ExecuteDelete("DELETE FROM dbo.Veterinarians WHERE VeterinarianId=@Id", veterinarianId);

    public List<Pet> GetPets()
    {
        var result = new List<Pet>();
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(
            @"SELECT p.PetId, p.OwnerId, p.Name, p.Species, p.Breed, p.BirthDate, o.FullName
              FROM dbo.Pets p INNER JOIN dbo.Owners o ON o.OwnerId=p.OwnerId ORDER BY p.Name", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Pet
            {
                PetId = reader.GetInt32(0),
                OwnerId = reader.GetInt32(1),
                Name = reader.GetString(2),
                Species = reader.GetString(3),
                Breed = ReadNullableString(reader, 4),
                BirthDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                OwnerName = reader.GetString(6)
            });
        }
        return result;
    }

    public void SavePet(Pet pet)
    {
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(pet.PetId == 0
            ? "INSERT INTO dbo.Pets (OwnerId, Name, Species, Breed, BirthDate) VALUES (@OwnerId, @Name, @Species, @Breed, @BirthDate)"
            : "UPDATE dbo.Pets SET OwnerId=@OwnerId, Name=@Name, Species=@Species, Breed=@Breed, BirthDate=@BirthDate WHERE PetId=@PetId", connection);
        command.Parameters.Add("@OwnerId", SqlDbType.Int).Value = pet.OwnerId;
        AddText(command, "@Name", 100, pet.Name);
        AddText(command, "@Species", 60, pet.Species);
        AddText(command, "@Breed", 80, pet.Breed);
        command.Parameters.Add("@BirthDate", SqlDbType.Date).Value =
            pet.BirthDate.HasValue ? pet.BirthDate.Value.Date : DBNull.Value;
        if (pet.PetId != 0) command.Parameters.Add("@PetId", SqlDbType.Int).Value = pet.PetId;
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeletePet(int petId) => ExecuteDelete("DELETE FROM dbo.Pets WHERE PetId=@Id", petId);

    public List<Consultation> GetConsultations()
    {
        var result = new List<Consultation>();
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(
            @"SELECT c.ConsultationId, c.PetId, c.VeterinarianId, c.ConsultationDate, c.Reason, c.Notes,
                     p.Name, v.FullName
              FROM dbo.Consultations c
              INNER JOIN dbo.Pets p ON p.PetId=c.PetId
              INNER JOIN dbo.Veterinarians v ON v.VeterinarianId=c.VeterinarianId
              ORDER BY c.ConsultationDate DESC", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Consultation
            {
                ConsultationId = reader.GetInt32(0),
                PetId = reader.GetInt32(1),
                VeterinarianId = reader.GetInt32(2),
                ConsultationDate = reader.GetDateTime(3),
                Reason = reader.GetString(4),
                Notes = ReadNullableString(reader, 5),
                PetName = reader.GetString(6),
                VeterinarianName = reader.GetString(7)
            });
        }
        return result;
    }

    public void RegisterConsultation(Consultation consultation)
    {
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(
            @"INSERT INTO dbo.Consultations
                (PetId, VeterinarianId, ConsultationDate, Reason, Notes)
              VALUES (@PetId, @VeterinarianId, @ConsultationDate, @Reason, @Notes)", connection);
        command.Parameters.Add("@PetId", SqlDbType.Int).Value = consultation.PetId;
        command.Parameters.Add("@VeterinarianId", SqlDbType.Int).Value = consultation.VeterinarianId;
        command.Parameters.Add("@ConsultationDate", SqlDbType.DateTime2).Value = consultation.ConsultationDate;
        AddText(command, "@Reason", 200, consultation.Reason);
        AddText(command, "@Notes", 1000, consultation.Notes);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void ExecuteDelete(string sql, int id)
    {
        using var connection = SqlConnectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void AddText(SqlCommand command, string name, int size, string? value)
    {
        command.Parameters.Add(name, SqlDbType.NVarChar, size).Value =
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
    }

    private static string? ReadNullableString(SqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
}