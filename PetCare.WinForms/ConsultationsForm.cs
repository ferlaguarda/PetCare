using PetCare.Business;
using PetCare.Entities;

namespace PetCare.WinForms;

public partial class ConsultationsForm : Form
{
    private readonly PetCareService _service = new();

    public ConsultationsForm()
    {
        InitializeComponent();
        LoadLookups();
        LoadConsultations();
    }

    private void LoadLookups()
    {
        try
        {
            comboBoxPet.DataSource = _service.GetPets();
            comboBoxPet.DisplayMember = nameof(Pet.Name);
            comboBoxPet.ValueMember = nameof(Pet.PetId);

            comboBoxVeterinarian.DataSource = _service.GetVeterinarians();
            comboBoxVeterinarian.DisplayMember = nameof(Veterinarian.FullName);
            comboBoxVeterinarian.ValueMember = nameof(Veterinarian.VeterinarianId);
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void LoadConsultations()
    {
        try
        {
            dataGridViewConsultations.DataSource = _service.GetConsultations();
            if (dataGridViewConsultations.Columns["ConsultationId"] is not null)
                dataGridViewConsultations.Columns["ConsultationId"].Visible = false;
            if (dataGridViewConsultations.Columns["PetId"] is not null)
                dataGridViewConsultations.Columns["PetId"].Visible = false;
            if (dataGridViewConsultations.Columns["VeterinarianId"] is not null)
                dataGridViewConsultations.Columns["VeterinarianId"].Visible = false;
            if (dataGridViewConsultations.Columns["ConsultationDate"] is not null)
                dataGridViewConsultations.Columns["ConsultationDate"].DefaultCellStyle.Format = "g";
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void buttonRegister_Click(object? sender, EventArgs e)
    {
        try
        {
            _service.RegisterConsultation(new Consultation
            {
                PetId = comboBoxPet.SelectedValue is int petId ? petId : 0,
                VeterinarianId = comboBoxVeterinarian.SelectedValue is int veterinarianId ? veterinarianId : 0,
                ConsultationDate = dateTimePickerConsultation.Value,
                Reason = textBoxReason.Text,
                Notes = textBoxNotes.Text
            });
            textBoxReason.Clear();
            textBoxNotes.Clear();
            dateTimePickerConsultation.Value = DateTime.Now;
            LoadConsultations();
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void buttonClose_Click(object? sender, EventArgs e) => Close();
}