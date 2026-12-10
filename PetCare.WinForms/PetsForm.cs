using PetCare.Business;
using PetCare.Entities;

namespace PetCare.WinForms;

public partial class PetsForm : Form
{
    private readonly PetCareService _service = new();
    private int _selectedPetId;
    private bool _loading;

    public PetsForm()
    {
        InitializeComponent();
        LoadOwners();
        LoadPets();
    }

    private void LoadOwners()
    {
        try
        {
            comboBoxOwner.DataSource = _service.GetOwners();
            comboBoxOwner.DisplayMember = nameof(PetCare.Entities.Owner.FullName);
            comboBoxOwner.ValueMember = nameof(PetCare.Entities.Owner.OwnerId);
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void LoadPets()
    {
        try
        {
            _loading = true;
            dataGridViewPets.DataSource = _service.GetPets();
            if (dataGridViewPets.Columns["PetId"] is not null)
                dataGridViewPets.Columns["PetId"].Visible = false;
            if (dataGridViewPets.Columns["OwnerId"] is not null)
                dataGridViewPets.Columns["OwnerId"].Visible = false;
            if (dataGridViewPets.Columns["BirthDate"] is not null)
                dataGridViewPets.Columns["BirthDate"].DefaultCellStyle.Format = "d";
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
        finally { _loading = false; }
    }

    private void buttonNew_Click(object? sender, EventArgs e) => ClearFields();

    private void buttonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            _service.SavePet(new Pet
            {
                PetId = _selectedPetId,
                OwnerId = comboBoxOwner.SelectedValue is int ownerId ? ownerId : 0,
                Name = textBoxName.Text,
                Species = textBoxSpecies.Text,
                Breed = textBoxBreed.Text,
                BirthDate = checkBoxNoBirthDate.Checked ? null : dateTimePickerBirthDate.Value.Date
            });
            LoadPets();
            ClearFields();
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void buttonDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedPetId == 0) return;
        try
        {
            _service.DeletePet(_selectedPetId);
            LoadPets();
            ClearFields();
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void dataGridViewPets_SelectionChanged(object? sender, EventArgs e)
    {
        if (_loading || dataGridViewPets.CurrentRow?.DataBoundItem is not Pet pet) return;
        _selectedPetId = pet.PetId;
        comboBoxOwner.SelectedValue = pet.OwnerId;
        textBoxName.Text = pet.Name;
        textBoxSpecies.Text = pet.Species;
        textBoxBreed.Text = pet.Breed;
        checkBoxNoBirthDate.Checked = !pet.BirthDate.HasValue;
        if (pet.BirthDate.HasValue) dateTimePickerBirthDate.Value = pet.BirthDate.Value;
    }

    private void checkBoxNoBirthDate_CheckedChanged(object? sender, EventArgs e) =>
        dateTimePickerBirthDate.Enabled = !checkBoxNoBirthDate.Checked;

    private void ClearFields()
    {
        _selectedPetId = 0;
        if (comboBoxOwner.Items.Count > 0) comboBoxOwner.SelectedIndex = 0;
        textBoxName.Clear();
        textBoxSpecies.Clear();
        textBoxBreed.Clear();
        dateTimePickerBirthDate.Value = DateTime.Today;
        checkBoxNoBirthDate.Checked = false;
        dataGridViewPets.ClearSelection();
    }

    private void buttonClose_Click(object? sender, EventArgs e) => Close();
}