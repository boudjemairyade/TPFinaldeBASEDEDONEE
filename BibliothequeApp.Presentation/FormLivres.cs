using BibliothequeApp.Business.Services;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormLivres : Form
{
    private readonly ILivreService _livreService;
    private DataGridView dgvLivres;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnRechercher;
    private TextBox txtRecherche;
    private Button btnFermer;

    public FormLivres(ILivreService livreService)
    {
        _livreService = livreService;
        InitializeComponent();
        ChargerLivres();
    }

    private void InitializeComponent()
    {
        this.dgvLivres = new DataGridView();
        this.btnAjouter = new Button();
        this.btnModifier = new Button();
        this.btnSupprimer = new Button();
        this.btnRechercher = new Button();
        this.txtRecherche = new TextBox();
        this.btnFermer = new Button();

        this.SuspendLayout();

        this.dgvLivres.Location = new System.Drawing.Point(12, 50);
        this.dgvLivres.Size = new System.Drawing.Size(900, 400);
        this.dgvLivres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvLivres.MultiSelect = false;
        this.dgvLivres.ReadOnly = true;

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
        this.Controls.Add(this.dgvLivres);
        this.Controls.Add(this.txtRecherche);
        this.Controls.Add(this.btnRechercher);
        this.Controls.Add(this.btnAjouter);
        this.Controls.Add(this.btnModifier);
        this.Controls.Add(this.btnSupprimer);
        this.Controls.Add(this.btnFermer);
        this.Text = "Gestion des Livres";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;

        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void ChargerLivres()
    {
        var livres = _livreService.GetAllLivres().ToList();
        dgvLivres.DataSource = livres.Select(l => new
        {
            l.Id,
            l.Titre,
            l.Isbn,
            Quantite = l.QuantiteExemplaires,
            Disponibles = _livreService.GetNombreExemplairesDisponibles(l.Id),
            Auteurs = string.Join(", ", l.LivreAuteurs.Select(la => $"{la.Auteur.Prenom} {la.Auteur.Nom}")),
            Categories = string.Join(", ", l.LivreCategories.Select(lc => lc.Categorie.Nom))
        }).ToList();
    }

    private void BtnRechercher_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtRecherche.Text))
        {
            ChargerLivres();
            return;
        }

        var livres = _livreService.RechercherLivres(txtRecherche.Text).ToList();
        dgvLivres.DataSource = livres.Select(l => new
        {
            l.Id,
            l.Titre,
            l.Isbn,
            Quantite = l.QuantiteExemplaires,
            Disponibles = _livreService.GetNombreExemplairesDisponibles(l.Id),
            Auteurs = string.Join(", ", l.LivreAuteurs.Select(la => $"{la.Auteur.Prenom} {la.Auteur.Nom}")),
            Categories = string.Join(", ", l.LivreCategories.Select(lc => lc.Categorie.Nom))
        }).ToList();
    }

    private void BtnAjouter_Click(object? sender, EventArgs e)
    {
        var form = new FormLivreDetail(_livreService, null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            ChargerLivres();
        }
    }

    private void BtnModifier_Click(object? sender, EventArgs e)
    {
        if (dgvLivres.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner un livre à modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var id = (int)dgvLivres.SelectedRows[0].Cells[0].Value;
        var livre = _livreService.GetLivreById(id);
        if (livre != null)
        {
            var form = new FormLivreDetail(_livreService, livre);
            if (form.ShowDialog() == DialogResult.OK)
            {
                ChargerLivres();
            }
        }
    }

    private void BtnSupprimer_Click(object? sender, EventArgs e)
    {
        if (dgvLivres.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner un livre à supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce livre ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            var id = (int)dgvLivres.SelectedRows[0].Cells[0].Value;
            _livreService.DeleteLivre(id);
            ChargerLivres();
        }
    }

    private void BtnFermer_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

