#nullable enable
namespace PetCare.WinForms;

partial class OwnersForm
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dataGridViewOwners = null!;
    private TextBox textBoxName = null!;
    private TextBox textBoxPhone = null!;
    private TextBox textBoxEmail = null!;
    private TextBox textBoxAddress = null!;
    private Button buttonNew = null!;
    private Button buttonSave = null!;
    private Button buttonDelete = null!;
    private Button buttonClose = null!;
    private Label labelName = null!;
    private Label labelPhone = null!;
    private Label labelEmail = null!;
    private Label labelAddress = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dataGridViewOwners = new DataGridView();
        textBoxName = new TextBox();
        textBoxPhone = new TextBox();
        textBoxEmail = new TextBox();
        textBoxAddress = new TextBox();
        buttonNew = new Button();
        buttonSave = new Button();
        buttonDelete = new Button();
        buttonClose = new Button();
        labelName = new Label();
        labelPhone = new Label();
        labelEmail = new Label();
        labelAddress = new Label();
        ((System.ComponentModel.ISupportInitialize)dataGridViewOwners).BeginInit();
        SuspendLayout();
        labelName.AutoSize = true; labelName.Location = new Point(20, 24); labelName.Text = "Nombre";
        textBoxName.Location = new Point(20, 45); textBoxName.Size = new Size(245, 23);
        labelPhone.AutoSize = true; labelPhone.Location = new Point(20, 82); labelPhone.Text = "Teléfono";
        textBoxPhone.Location = new Point(20, 103); textBoxPhone.Size = new Size(245, 23);
        labelEmail.AutoSize = true; labelEmail.Location = new Point(20, 140); labelEmail.Text = "Email";
        textBoxEmail.Location = new Point(20, 161); textBoxEmail.Size = new Size(245, 23);
        labelAddress.AutoSize = true; labelAddress.Location = new Point(20, 198); labelAddress.Text = "Dirección";
        textBoxAddress.Location = new Point(20, 219); textBoxAddress.Size = new Size(245, 23);
        buttonNew.Location = new Point(20, 270); buttonNew.Size = new Size(110, 34); buttonNew.Text = "Nuevo"; buttonNew.Click += buttonNew_Click;
        buttonSave.Location = new Point(145, 270); buttonSave.Size = new Size(120, 34); buttonSave.Text = "Guardar"; buttonSave.Click += buttonSave_Click;
        buttonDelete.Location = new Point(20, 318); buttonDelete.Size = new Size(110, 34); buttonDelete.Text = "Eliminar"; buttonDelete.Click += buttonDelete_Click;
        buttonClose.Location = new Point(145, 318); buttonClose.Size = new Size(120, 34); buttonClose.Text = "Cerrar"; buttonClose.Click += buttonClose_Click;
        dataGridViewOwners.AllowUserToAddRows = false;
        dataGridViewOwners.AllowUserToDeleteRows = false;
        dataGridViewOwners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewOwners.Location = new Point(290, 20);
        dataGridViewOwners.ReadOnly = true;
        dataGridViewOwners.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewOwners.MultiSelect = false;
        dataGridViewOwners.Size = new Size(650, 520);
        dataGridViewOwners.SelectionChanged += dataGridViewOwners_SelectionChanged;
        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 560);
        Controls.AddRange(new Control[] { labelName, textBoxName, labelPhone, textBoxPhone, labelEmail, textBoxEmail, labelAddress, textBoxAddress, buttonNew, buttonSave, buttonDelete, buttonClose, dataGridViewOwners });
        StartPosition = FormStartPosition.CenterParent; Text = "Propietarios"; Name = "OwnersForm";
        ((System.ComponentModel.ISupportInitialize)dataGridViewOwners).EndInit();
        ResumeLayout(false); PerformLayout();
    }
}