using PetCare.DataAccess;
using PetCare.Entities;

namespace PetCare.Business;

public class PetCareService
{
    private readonly PetCareRepository _repository = new();

    public List<Owner> GetOwners() => _repository.GetOwners();
    public void SaveOwner(Owner owner) => _repository.SaveOwner(owner);
    public void DeleteOwner(int ownerId) => _repository.DeleteOwner(ownerId);

    public List<Pet> GetPets() => _repository.GetPets();
    public void SavePet(Pet pet) => _repository.SavePet(pet);
    public void DeletePet(int petId) => _repository.DeletePet(petId);

    public List<Veterinarian> GetVeterinarians() => _repository.GetVeterinarians();
    public void SaveVeterinarian(Veterinarian veterinarian) => _repository.SaveVeterinarian(veterinarian);
    public void DeleteVeterinarian(int veterinarianId) => _repository.DeleteVeterinarian(veterinarianId);

    public List<Consultation> GetConsultations() => _repository.GetConsultations();
    public void RegisterConsultation(Consultation consultation) => _repository.RegisterConsultation(consultation);
}