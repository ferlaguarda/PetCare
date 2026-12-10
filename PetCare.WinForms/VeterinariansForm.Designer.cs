#nullable enable
namespace PetCare.WinForms;

partial class VeterinariansForm
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dataGridViewVeterinarians = null!;
    private TextBox textBoxName = null!;
    private TextBox textBoxPhone = null!;
    private TextBox textBoxEmail = null!;
    private TextBox textBoxLicense = null!;
    private Button buttonNew = null!; private Button buttonSave = null!; private Button buttonDelete = null!; private Button buttonClose = null!;
    private Label labelName = null!; private Label labelPhone = null!; private Label labelEmail = null!; private Label labelLicense = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dataGridViewVeterinarians = new DataGridView();
        textBoxName = new TextBox(); textBoxPhone = new TextBox(); textBoxEmail = new TextBox(); textBoxLicense = new TextBox();
        buttonNew = new Button(); buttonSave = new Button(); buttonDelete = new Button(); buttonClose = new Button();
        labelName = new Label(); labelPhone = new Label(); labelEmail = new Label(); labelLicense = new Label();
        ((System.ComponentModel.ISupportInitialize)dataGridViewVeterinarians).BeginInit();
        SuspendLayout();
        labelName.AutoSize = true; labelName.Location = new Point(20, 24); labelName.Text = "Nombre";
        textBoxName.Location = new Point(20, 45); textBoxName.Size = new Size(245, 23);
        labelPhone.AutoSize = true; labelPhone.Location = new Point(20, 82); labelPhone.Text = "Teléfono";
        textBoxPhone.Location = new Point(20, 103); textBoxPhone.Size = new Size(245, 23);
        labelEmail.AutoSize = true; labelEmail.Location = new Point(20, 140); labelEmail.Text = "Email";
        textBoxEmail.Location = new Point(20, 161); textBoxEmail.Size = new Size(245, 23);
        labelLicense.AutoSize = true; labelLicense.Location = new Point(20, 198); labelLicense.Text = "Número de registro";
        textBoxLicense.Location = new Point(20, 219); textBoxLicense.Size = new Size(245, 23);
        buttonNew.Location = new Point(20, 270); buttonNew.Size = new Size(110, 34); buttonNew.Text = "Nuevo"; buttonNew.Click += buttonNew_Click;
        buttonSave.Location = new Point(145, 270); buttonSave.Size = new Size(120, 34); buttonSave.Text = "Guardar"; buttonSave.Click += buttonSave_Click;
        buttonDelete.Location = new Point(20, 318); buttonDelete.Size = new Size(110, 34); buttonDelete.Text = "Eliminar"; buttonDelete.Click += buttonDelete_Click;
        buttonClose.Location = new Point(145, 318); buttonClose.Size = new Size(120, 34); buttonClose.Text = "Cerrar"; buttonClose.Click += buttonClose_Click;
        dataGridViewVeterinarians.AllowUserToAddRows = false; dataGridViewVeterinarians.AllowUserToDeleteRows = false;
        dataGridViewVeterinarians.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewVeterinarians.Location = new Point(290, 20); dataGridViewVeterinarians.ReadOnly = true;
        dataGridViewVeterinarians.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dataGridViewVeterinarians.MultiSelect = false;
        dataGridViewVeterinarians.Size = new Size(650, 520); dataGridViewVeterinarians.SelectionChanged += dataGridViewVeterinarians_SelectionChanged;
        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 560);
        Controls.AddRange(new Control[] { labelName, textBoxName, labelPhone, textBoxPhone, labelEmail, textBoxEmail, labelLicense, textBoxLicense, buttonNew, buttonSave, buttonDelete, buttonClose, dataGridViewVeterinarians });
        StartPosition = FormStartPosition.CenterParent; Text = "Veterinarios"; Name = "VeterinariansForm";
        ((System.ComponentModel.ISupportInitialize)dataGridViewVeterinarians).EndInit();
        ResumeLayout(false); PerformLayout();
    }
}