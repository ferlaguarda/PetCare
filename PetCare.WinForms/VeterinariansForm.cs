using PetCare.Business;
using PetCare.Entities;

namespace PetCare.WinForms;

public partial class VeterinariansForm : Form
{
    private readonly PetCareService _service = new();
    private int _selectedVeterinarianId;
    private bool _loading;

    public VeterinariansForm()
    {
        InitializeComponent();
        LoadVeterinarians();
    }

    private void LoadVeterinarians()
    {
        try
        {
            _loading = true;
            dataGridViewVeterinarians.DataSource = _service.GetVeterinarians();
            if (dataGridViewVeterinarians.Columns["VeterinarianId"] is not null)
                dataGridViewVeterinarians.Columns["VeterinarianId"].Visible = false;
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
        finally { _loading = false; }
    }

    private void buttonNew_Click(object? sender, EventArgs e) => ClearFields();

    private void buttonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            _service.SaveVeterinarian(new Veterinarian
            {
                VeterinarianId = _selectedVeterinarianId,
                FullName = textBoxName.Text,
                Phone = textBoxPhone.Text,
                Email = textBoxEmail.Text,
                LicenseNumber = textBoxLicense.Text
            });
            LoadVeterinarians();
            ClearFields();
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void buttonDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedVeterinarianId == 0) return;
        try
        {
            _service.DeleteVeterinarian(_selectedVeterinarianId);
            LoadVeterinarians();
            ClearFields();
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void dataGridViewVeterinarians_SelectionChanged(object? sender, EventArgs e)
    {
        if (_loading || dataGridViewVeterinarians.CurrentRow?.DataBoundItem is not Veterinarian veterinarian) return;
        _selectedVeterinarianId = veterinarian.VeterinarianId;
        textBoxName.Text = veterinarian.FullName;
        textBoxPhone.Text = veterinarian.Phone;
        textBoxEmail.Text = veterinarian.Email;
        textBoxLicense.Text = veterinarian.LicenseNumber;
    }

    private void ClearFields()
    {
        _selectedVeterinarianId = 0;
        textBoxName.Clear();
        textBoxPhone.Clear();
        textBoxEmail.Clear();
        textBoxLicense.Clear();
        dataGridViewVeterinarians.ClearSelection();
    }

    private void buttonClose_Click(object? sender, EventArgs e) => Close();
}