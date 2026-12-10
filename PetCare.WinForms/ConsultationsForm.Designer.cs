#nullable enable
namespace PetCare.WinForms;

partial class ConsultationsForm
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dataGridViewConsultations = null!;
    private ComboBox comboBoxPet = null!;
    private ComboBox comboBoxVeterinarian = null!;
    private DateTimePicker dateTimePickerConsultation = null!;
    private TextBox textBoxReason = null!;
    private TextBox textBoxNotes = null!;
    private Button buttonRegister = null!; private Button buttonClose = null!;
    private Label labelPet = null!; private Label labelVeterinarian = null!; private Label labelDate = null!; private Label labelReason = null!; private Label labelNotes = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dataGridViewConsultations = new DataGridView();
        comboBoxPet = new ComboBox(); comboBoxVeterinarian = new ComboBox(); dateTimePickerConsultation = new DateTimePicker();
        textBoxReason = new TextBox(); textBoxNotes = new TextBox(); buttonRegister = new Button(); buttonClose = new Button();
        labelPet = new Label(); labelVeterinarian = new Label(); labelDate = new Label(); labelReason = new Label(); labelNotes = new Label();
        ((System.ComponentModel.ISupportInitialize)dataGridViewConsultations).BeginInit();
        SuspendLayout();
        labelPet.AutoSize = true; labelPet.Location = new Point(20, 18); labelPet.Text = "Mascota";
        comboBoxPet.DropDownStyle = ComboBoxStyle.DropDownList; comboBoxPet.Location = new Point(20, 40); comboBoxPet.Size = new Size(245, 23);
        labelVeterinarian.AutoSize = true; labelVeterinarian.Location = new Point(20, 74); labelVeterinarian.Text = "Veterinario";
        comboBoxVeterinarian.DropDownStyle = ComboBoxStyle.DropDownList; comboBoxVeterinarian.Location = new Point(20, 96); comboBoxVeterinarian.Size = new Size(245, 23);
        labelDate.AutoSize = true; labelDate.Location = new Point(20, 130); labelDate.Text = "Fecha y hora";
        dateTimePickerConsultation.Format = DateTimePickerFormat.Custom; dateTimePickerConsultation.CustomFormat = "dd/MM/yyyy HH:mm";
        dateTimePickerConsultation.Location = new Point(20, 152); dateTimePickerConsultation.Size = new Size(245, 23); dateTimePickerConsultation.ShowUpDown = true;
        labelReason.AutoSize = true; labelReason.Location = new Point(20, 186); labelReason.Text = "Motivo";
        textBoxReason.Location = new Point(20, 208); textBoxReason.Size = new Size(245, 23);
        labelNotes.AutoSize = true; labelNotes.Location = new Point(20, 242); labelNotes.Text = "Observaciones";
        textBoxNotes.Location = new Point(20, 264); textBoxNotes.Multiline = true; textBoxNotes.Size = new Size(245, 90);
        buttonRegister.Location = new Point(20, 380); buttonRegister.Size = new Size(150, 36); buttonRegister.Text = "Registrar consulta"; buttonRegister.Click += buttonRegister_Click;
        buttonClose.Location = new Point(190, 380); buttonClose.Size = new Size(75, 36); buttonClose.Text = "Cerrar"; buttonClose.Click += buttonClose_Click;
        dataGridViewConsultations.AllowUserToAddRows = false; dataGridViewConsultations.AllowUserToDeleteRows = false;
        dataGridViewConsultations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewConsultations.Location = new Point(290, 20); dataGridViewConsultations.ReadOnly = true;
        dataGridViewConsultations.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dataGridViewConsultations.MultiSelect = false;
        dataGridViewConsultations.Size = new Size(650, 520);
        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 560);
        Controls.AddRange(new Control[] { labelPet, comboBoxPet, labelVeterinarian, comboBoxVeterinarian, labelDate, dateTimePickerConsultation, labelReason, textBoxReason, labelNotes, textBoxNotes, buttonRegister, buttonClose, dataGridViewConsultations });
        StartPosition = FormStartPosition.CenterParent; Text = "Consultas"; Name = "ConsultationsForm";
        ((System.ComponentModel.ISupportInitialize)dataGridViewConsultations).EndInit();
        ResumeLayout(false); PerformLayout();
    }
}