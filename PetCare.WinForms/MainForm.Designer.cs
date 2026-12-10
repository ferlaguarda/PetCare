#nullable enable
namespace PetCare.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Button buttonOwners = null!;
    private Button buttonPets = null!;
    private Button buttonVeterinarians = null!;
    private Button buttonConsultations = null!;
    private Label labelTitle = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        buttonOwners = new Button();
        buttonPets = new Button();
        buttonVeterinarians = new Button();
        buttonConsultations = new Button();
        labelTitle = new Label();
        SuspendLayout();
        labelTitle.AutoSize = true;
        labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        labelTitle.Location = new Point(28, 24);
        labelTitle.Name = "labelTitle";
        labelTitle.Size = new Size(174, 37);
        labelTitle.Text = "PetCare";
        buttonOwners.Location = new Point(32, 100);
        buttonOwners.Name = "buttonOwners";
        buttonOwners.Size = new Size(220, 58);
        buttonOwners.Text = "Propietarios";
        buttonOwners.UseVisualStyleBackColor = true;
        buttonOwners.Click += buttonOwners_Click;
        buttonPets.Location = new Point(272, 100);
        buttonPets.Name = "buttonPets";
        buttonPets.Size = new Size(220, 58);
        buttonPets.Text = "Mascotas";
        buttonPets.UseVisualStyleBackColor = true;
        buttonPets.Click += buttonPets_Click;
        buttonVeterinarians.Location = new Point(32, 176);
        buttonVeterinarians.Name = "buttonVeterinarians";
        buttonVeterinarians.Size = new Size(220, 58);
        buttonVeterinarians.Text = "Veterinarios";
        buttonVeterinarians.UseVisualStyleBackColor = true;
        buttonVeterinarians.Click += buttonVeterinarians_Click;
        buttonConsultations.Location = new Point(272, 176);
        buttonConsultations.Name = "buttonConsultations";
        buttonConsultations.Size = new Size(220, 58);
        buttonConsultations.Text = "Consultas";
        buttonConsultations.UseVisualStyleBackColor = true;
        buttonConsultations.Click += buttonConsultations_Click;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(530, 270);
        Controls.Add(labelTitle);
        Controls.Add(buttonOwners);
        Controls.Add(buttonPets);
        Controls.Add(buttonVeterinarians);
        Controls.Add(buttonConsultations);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PetCare - Inicio";
        ResumeLayout(false);
        PerformLayout();
    }
}