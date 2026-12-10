#nullable enable
namespace PetCare.WinForms;

partial class PetsForm
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dataGridViewPets = null!;
    private ComboBox comboBoxOwner = null!;
    private TextBox textBoxName = null!;
    private TextBox textBoxSpecies = null!;
    private TextBox textBoxBreed = null!;
    private DateTimePicker dateTimePickerBirthDate = null!;
    private CheckBox checkBoxNoBirthDate = null!;
    private Button buttonNew = null!;
    private Button buttonSave = null!;
    private Button buttonDelete = null!;
    private Button buttonClose = null!;
    private Label labelOwner = null!;
    private Label labelName = null!;
    private Label labelSpecies = null!;
    private Label labelBreed = null!;
    private Label labelBirthDate = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dataGridViewPets = new DataGridView();
        comboBoxOwner = new ComboBox();
        textBoxName = new TextBox();
        textBoxSpecies = new TextBox();
        textBoxBreed = new TextBox();
        dateTimePickerBirthDate = new DateTimePicker();
        checkBoxNoBirthDate = new CheckBox();
        buttonNew = new Button(); buttonSave = new Button(); buttonDelete = new Button(); buttonClose = new Button();
        labelOwner = new Label(); labelName = new Label(); labelSpecies = new Label(); labelBreed = new Label(); labelBirthDate = new Label();
        ((System.ComponentModel.ISupportInitialize)dataGridViewPets).BeginInit();
        SuspendLayout();
        labelOwner.AutoSize = true; labelOwner.Location = new Point(20, 20); labelOwner.Text = "Propietario";
        comboBoxOwner.DropDownStyle = ComboBoxStyle.DropDownList; comboBoxOwner.Location = new Point(20, 42); comboBoxOwner.Size = new Size(245, 23);
        labelName.AutoSize = true; labelName.Location = new Point(20, 76); labelName.Text = "Nombre";
        textBoxName.Location = new Point(20, 98); textBoxName.Size = new Size(245, 23);
        labelSpecies.AutoSize = true; labelSpecies.Location = new Point(20, 132); labelSpecies.Text = "Especie";
        textBoxSpecies.Location = new Point(20, 154); textBoxSpecies.Size = new Size(245, 23);
        labelBreed.AutoSize = true; labelBreed.Location = new Point(20, 188); labelBreed.Text = "Raza";
        textBoxBreed.Location = new Point(20, 210); textBoxBreed.Size = new Size(245, 23);
        labelBirthDate.AutoSize = true; labelBirthDate.Location = new Point(20, 244); labelBirthDate.Text = "Fecha de nacimiento";
        dateTimePickerBirthDate.Format = DateTimePickerFormat.Short; dateTimePickerBirthDate.Location = new Point(20, 266); dateTimePickerBirthDate.Size = new Size(145, 23);
        checkBoxNoBirthDate.AutoSize = true; checkBoxNoBirthDate.Location = new Point(20, 296); checkBoxNoBirthDate.Text = "Sin fecha"; checkBoxNoBirthDate.CheckedChanged += checkBoxNoBirthDate_CheckedChanged;
        buttonNew.Location = new Point(20, 340); buttonNew.Size = new Size(110, 34); buttonNew.Text = "Nuevo"; buttonNew.Click += buttonNew_Click;
        buttonSave.Location = new Point(145, 340); buttonSave.Size = new Size(120, 34); buttonSave.Text = "Guardar"; buttonSave.Click += buttonSave_Click;
        buttonDelete.Location = new Point(20, 388); buttonDelete.Size = new Size(110, 34); buttonDelete.Text = "Eliminar"; buttonDelete.Click += buttonDelete_Click;
        buttonClose.Location = new Point(145, 388); buttonClose.Size = new Size(120, 34); buttonClose.Text = "Cerrar"; buttonClose.Click += buttonClose_Click;
        dataGridViewPets.AllowUserToAddRows = false; dataGridViewPets.AllowUserToDeleteRows = false;
        dataGridViewPets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewPets.Location = new Point(290, 20); dataGridViewPets.ReadOnly = true;
        dataGridViewPets.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dataGridViewPets.MultiSelect = false;
        dataGridViewPets.Size = new Size(650, 520); dataGridViewPets.SelectionChanged += dataGridViewPets_SelectionChanged;
        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 560);
        Controls.AddRange(new Control[] { labelOwner, comboBoxOwner, labelName, textBoxName, labelSpecies, textBoxSpecies, labelBreed, textBoxBreed, labelBirthDate, dateTimePickerBirthDate, checkBoxNoBirthDate, buttonNew, buttonSave, buttonDelete, buttonClose, dataGridViewPets });
        StartPosition = FormStartPosition.CenterParent; Text = "Mascotas"; Name = "PetsForm";
        ((System.ComponentModel.ISupportInitialize)dataGridViewPets).EndInit();
        ResumeLayout(false); PerformLayout();
    }
}