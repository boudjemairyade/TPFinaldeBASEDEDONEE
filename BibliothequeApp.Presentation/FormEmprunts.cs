using BibliothequeApp.Business.Services;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormEmprunts : Form
{
    private readonly IEmpruntService _empruntService;
    private DataGridView dgvEmprunts;
    private Button btnNouvelEmprunt;
    private Button btnRetourner;
    private Button btnFermer;

    public FormEmprunts(IEmpruntService empruntService)
    {
        _empruntService = empruntService;
        InitializeComponent();
        ChargerEmprunts();
    }

    private void InitializeComponent()
    {
        this.dgvEmprunts = new DataGridView();
        this.btnNouvelEmprunt = new Button();
        this.btnRetourner = new Button();
        this.btnFermer = new Button();

        this.SuspendLayout();

        this.dgvEmprunts.Location = new System.Drawing.Point(12, 12);
        this.dgvEmprunts.Size = new System.Drawing.Size(900, 400);
        this.dgvEmprunts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvEmprunts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvEmprunts.MultiSelect = false;
        this.dgvEmprunts.ReadOnly = true;

        this.btnNouvelEmprunt.Location = new System.Drawing.Point(12, 430);
        this.btnNouvelEmprunt.Size = new System.Drawing.Size(120, 30);
        this.btnNouvelEmprunt.Text = "Nouvel Emprunt";
        this.btnNouvelEmprunt.Click += BtnNouvelEmprunt_Click;

        this.btnRetourner.Location = new System.Drawing.Point(140, 430);
        this.btnRetourner.Size = new System.Drawing.Size(120, 30);
        this.btnRetourner.Text = "Retourner";
        this.btnRetourner.Click += BtnRetourner_Click;

        this.btnFermer.Location = new System.Drawing.Point(812, 430);
        this.btnFermer.Size = new System.Drawing.Size(100, 30);
        this.btnFermer.Text = "Fermer";
        this.btnFermer.Click += BtnFermer_Click;

        this.ClientSize = new System.Drawing.Size(924, 472);
        this.Controls.Add(this.dgvEmprunts);
        this.Controls.Add(this.btnNouvelEmprunt);
        this.Controls.Add(this.btnRetourner);
        this.Controls.Add(this.btnFermer);
        this.Text = "Gestion des Emprunts";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;

        this.ResumeLayout(false);
    }

    private void ChargerEmprunts()
    {
        var emprunts = _empruntService.GetAllEmprunts().ToList();
        dgvEmprunts.DataSource = emprunts.Select(e => new
        {
            e.Id,
            Usager = $"{e.Usager.Prenom} {e.Usager.Nom}",
            Livre = e.Livre.Titre,
            e.DateEmprunt,
            e.DateRetourPrevue,
            e.DateRetourEffective,
            e.Etat,
            e.Penalite
        }).ToList();
    }

    private void BtnNouvelEmprunt_Click(object? sender, EventArgs e)
    {
        var form = new FormEmpruntDetail(_empruntService, null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            ChargerEmprunts();
        }
    }

    private void BtnRetourner_Click(object? sender, EventArgs e)
    {
        if (dgvEmprunts.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner un emprunt à retourner.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var id = (int)dgvEmprunts.SelectedRows[0].Cells[0].Value;
        _empruntService.RetournerEmprunt(id);
        ChargerEmprunts();
        MessageBox.Show("Emprunt retourné avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnFermer_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

