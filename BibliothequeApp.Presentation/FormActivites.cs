using BibliothequeApp.Business.Services;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormActivites : Form
{
    private readonly IActiviteService _activiteService;
    private DataGridView dgvActivites;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnFermer;

    public FormActivites(IActiviteService activiteService)
    {
        _activiteService = activiteService;
        InitializeComponent();
        ChargerActivites();
    }

    private void InitializeComponent()
    {
        this.dgvActivites = new DataGridView();
        this.btnAjouter = new Button();
        this.btnModifier = new Button();
        this.btnSupprimer = new Button();
        this.btnFermer = new Button();

        this.SuspendLayout();

        this.dgvActivites.Location = new System.Drawing.Point(12, 12);
        this.dgvActivites.Size = new System.Drawing.Size(900, 400);
        this.dgvActivites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvActivites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvActivites.MultiSelect = false;
        this.dgvActivites.ReadOnly = true;

        this.btnAjouter.Location = new System.Drawing.Point(12, 430);
        this.btnAjouter.Size = new System.Drawing.Size(100, 30);
        this.btnAjouter.Text = "Ajouter";
        this.btnAjouter.Click += BtnAjouter_Click;

        this.btnModifier.Location = new System.Drawing.Point(120, 430);
        this.btnModifier.Size = new System.Drawing.Size(100, 30);
        this.btnModifier.Text = "Modifier";
        this.btnModifier.Click += BtnModifier_Click;

        this.btnSupprimer.Location = new System.Drawing.Point(228, 430);
        this.btnSupprimer.Size = new System.Drawing.Size(100, 30);
        this.btnSupprimer.Text = "Supprimer";
        this.btnSupprimer.Click += BtnSupprimer_Click;

        this.btnFermer.Location = new System.Drawing.Point(812, 430);
        this.btnFermer.Size = new System.Drawing.Size(100, 30);
        this.btnFermer.Text = "Fermer";
        this.btnFermer.Click += BtnFermer_Click;

        this.ClientSize = new System.Drawing.Size(924, 472);
        this.Controls.Add(this.dgvActivites);
        this.Controls.Add(this.btnAjouter);
        this.Controls.Add(this.btnModifier);
        this.Controls.Add(this.btnSupprimer);
        this.Controls.Add(this.btnFermer);
        this.Text = "Gestion des Activités";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;

        this.ResumeLayout(false);
    }

    private void ChargerActivites()
    {
        var activites = _activiteService.GetAllActivites().ToList();
        dgvActivites.DataSource = activites.Select(a => new
        {
            a.Id,
            a.Titre,
            a.Type,
            a.DateActivite,
            a.CapaciteMax,
            Participations = a.Participations.Count,
            Organisateur = $"{a.Employe.Prenom} {a.Employe.Nom}"
        }).ToList();
    }

    private void BtnAjouter_Click(object? sender, EventArgs e)
    {
        var form = new FormActiviteDetail(_activiteService, null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            ChargerActivites();
        }
    }

    private void BtnModifier_Click(object? sender, EventArgs e)
    {
        if (dgvActivites.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner une activité à modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var id = (int)dgvActivites.SelectedRows[0].Cells[0].Value;
        var activite = _activiteService.GetActiviteById(id);
        if (activite != null)
        {
            var form = new FormActiviteDetail(_activiteService, activite);
            if (form.ShowDialog() == DialogResult.OK)
            {
                ChargerActivites();
            }
        }
    }

    private void BtnSupprimer_Click(object? sender, EventArgs e)
    {
        if (dgvActivites.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner une activité à supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette activité ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            var id = (int)dgvActivites.SelectedRows[0].Cells[0].Value;
            _activiteService.DeleteActivite(id);
            ChargerActivites();
        }
    }

    private void BtnFermer_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

