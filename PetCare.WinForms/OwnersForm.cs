using PetCare.Business;
using PetCare.Entities;

namespace PetCare.WinForms;

public partial class OwnersForm : Form
{
    private readonly PetCareService _service = new();
    private int _selectedOwnerId;
    private bool _loading;

    public OwnersForm()
    {
        InitializeComponent();
        LoadOwners();
    }

    private void LoadOwners()
    {
        try
        {
            _loading = true;
            dataGridViewOwners.DataSource = _service.GetOwners();
            if (dataGridViewOwners.Columns["OwnerId"] is not null)
                dataGridViewOwners.Columns["OwnerId"].Visible = false;
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
        finally { _loading = false; }
    }

    private void buttonNew_Click(object? sender, EventArgs e) => ClearFields();

    private void buttonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            _service.SaveOwner(new Owner
            {
                OwnerId = _selectedOwnerId,
                FullName = textBoxName.Text,
                Phone = textBoxPhone.Text,
                Email = textBoxEmail.Text,
                Address = textBoxAddress.Text
            });
            LoadOwners();
            ClearFields();
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void buttonDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedOwnerId == 0) return;
        try
        {
            _service.DeleteOwner(_selectedOwnerId);
            LoadOwners();
            ClearFields();
        }
        catch (Exception ex) { UiMessages.ShowError(this, ex); }
    }

    private void dataGridViewOwners_SelectionChanged(object? sender, EventArgs e)
    {
        if (_loading || dataGridViewOwners.CurrentRow?.DataBoundItem is not Owner owner) return;
        _selectedOwnerId = owner.OwnerId;
        textBoxName.Text = owner.FullName;
        textBoxPhone.Text = owner.Phone;
        textBoxEmail.Text = owner.Email;
        textBoxAddress.Text = owner.Address;
    }

    private void ClearFields()
    {
        _selectedOwnerId = 0;
        textBoxName.Clear();
        textBoxPhone.Clear();
        textBoxEmail.Clear();
        textBoxAddress.Clear();
        dataGridViewOwners.ClearSelection();
    }

    private void buttonClose_Click(object? sender, EventArgs e) => Close();
}