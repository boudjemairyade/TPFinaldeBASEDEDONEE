using BibliothequeApp.Business.Services;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormUsagers : Form
{
    private readonly IUsagerService _usagerService;
    private DataGridView dgvUsagers;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnRechercher;
    private TextBox txtRecherche;
    private Button btnFermer;

    public FormUsagers(IUsagerService usagerService)
    {
        _usagerService = usagerService;
        InitializeComponent();
        ChargerUsagers();
    }

    private void InitializeComponent()
    {
        this.dgvUsagers = new DataGridView();
        this.btnAjouter = new Button();
        this.btnModifier = new Button();
        this.btnSupprimer = new Button();
        this.btnRechercher = new Button();
        this.txtRecherche = new TextBox();
        this.btnFermer = new Button();

        this.SuspendLayout();

        this.dgvUsagers.Location = new System.Drawing.Point(12, 50);
        this.dgvUsagers.Size = new System.Drawing.Size(900, 400);
        this.dgvUsagers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvUsagers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvUsagers.MultiSelect = false;
        this.dgvUsagers.ReadOnly = true;

        this.txtRecherche.Location = new System.Drawing.Point(12, 12);
        this.txtRecherche.Size = new System.Drawing.Size(300, 27);

        this.btnRechercher.Location = new System.Drawing.Point(320, 12);
        this.btnRechercher.Size = new System.Drawing.Size(100, 27);
        this.btnRechercher.Text = "Rechercher";
        this.btnRechercher.Click += BtnRechercher_Click;

        this.btnAjouter.Location = new System.Drawing.Point(12, 460);
        this.btnAjouter.Size = new System.Drawing.Size(100, 30);
        this.btnAjouter.Text = "Ajouter";
        this.btnAjouter.Click += BtnAjouter_Click;

        this.btnModifier.Location = new System.Drawing.Point(120, 460);
        this.btnModifier.Size = new System.Drawing.Size(100, 30);
        this.btnModifier.Text = "Modifier";
        this.btnModifier.Click += BtnModifier_Click;

        this.btnSupprimer.Location = new System.Drawing.Point(228, 460);
        this.btnSupprimer.Size = new System.Drawing.Size(100, 30);
        this.btnSupprimer.Text = "Supprimer";
        this.btnSupprimer.Click += BtnSupprimer_Click;

        this.btnFermer.Location = new System.Drawing.Point(812, 460);
        this.btnFermer.Size = new System.Drawing.Size(100, 30);
        this.btnFermer.Text = "Fermer";
        this.btnFermer.Click += BtnFermer_Click;

        this.ClientSize = new System.Drawing.Size(924, 502);
        this.Controls.Add(this.dgvUsagers);
        this.Controls.Add(this.txtRecherche);
        this.Controls.Add(this.btnRechercher);
        this.Controls.Add(this.btnAjouter);
        this.Controls.Add(this.btnModifier);
        this.Controls.Add(this.btnSupprimer);
        this.Controls.Add(this.btnFermer);
        this.Text = "Gestion des Usagers";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;

        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void ChargerUsagers()
    {
        var usagers = _usagerService.GetAllUsagers().ToList();
        dgvUsagers.DataSource = usagers.Select(u => new
        {
            u.Id,
            u.Nom,
            u.Prenom,
            u.Email,
            u.Telephone,
            Type = u.TypeUsager.Nom,
            Statut = u.EstActif ? "Actif" : "Inactif",
            u.DateInscription
        }).ToList();
    }

    private void BtnRechercher_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtRecherche.Text))
        {
            ChargerUsagers();
            return;
        }

        var usagers = _usagerService.RechercherUsagers(txtRecherche.Text).ToList();
        dgvUsagers.DataSource = usagers.Select(u => new
        {
            u.Id,
            u.Nom,
            u.Prenom,
            u.Email,
            u.Telephone,
            Type = u.TypeUsager.Nom,
            Statut = u.EstActif ? "Actif" : "Inactif",
            u.DateInscription
        }).ToList();
    }

    private void BtnAjouter_Click(object? sender, EventArgs e)
    {
        var form = new FormUsagerDetail(_usagerService, null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            ChargerUsagers();
        }
    }

    private void BtnModifier_Click(object? sender, EventArgs e)
    {
        if (dgvUsagers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner un usager à modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var id = (int)dgvUsagers.SelectedRows[0].Cells[0].Value;
        var usager = _usagerService.GetUsagerById(id);
        if (usager != null)
        {
            var form = new FormUsagerDetail(_usagerService, usager);
            if (form.ShowDialog() == DialogResult.OK)
            {
                ChargerUsagers();
            }
        }
    }

    private void BtnSupprimer_Click(object? sender, EventArgs e)
    {
        if (dgvUsagers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner un usager à supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet usager ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            var id = (int)dgvUsagers.SelectedRows[0].Cells[0].Value;
            _usagerService.DeleteUsager(id);
            ChargerUsagers();
        }
    }

    private void BtnFermer_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

