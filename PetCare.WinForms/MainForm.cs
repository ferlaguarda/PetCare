namespace PetCare.WinForms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void buttonOwners_Click(object? sender, EventArgs e) =>
        new OwnersForm().ShowDialog(this);

    private void buttonPets_Click(object? sender, EventArgs e) =>
        new PetsForm().ShowDialog(this);

    private void buttonVeterinarians_Click(object? sender, EventArgs e) =>
        new VeterinariansForm().ShowDialog(this);

    private void buttonConsultations_Click(object? sender, EventArgs e) =>
        new ConsultationsForm().ShowDialog(this);
}