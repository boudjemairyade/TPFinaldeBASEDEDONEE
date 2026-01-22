using BibliothequeApp.Business.Services;
using BibliothequeApp.Data.Repositories;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormRapports : Form
{
    private readonly IEmpruntService _empruntService;
    private readonly IParticipationService _participationService;
    private readonly IEvaluationService _evaluationService;
    private readonly IUsagerRepository _usagerRepository;
    private readonly IActiviteRepository _activiteRepository;
    private readonly ILivreRepository _livreRepository;
    private TabControl tabControl;
    private DataGridView dgvEmpruntsUsager;
    private DataGridView dgvParticipations;
    private DataGridView dgvEvaluations;
    private ComboBox cmbUsager;
    private ComboBox cmbActivite;
    private ComboBox cmbLivre;
    private Button btnFermer;
    private Label lblMessageEmprunts;
    private Label lblMessageParticipations;
    private Label lblMessageEvaluations;
    private Label lblMoyenneEvaluation;

    public FormRapports(
        IEmpruntService empruntService,
        IParticipationService participationService,
        IEvaluationService evaluationService,
        IUsagerRepository usagerRepository,
        IActiviteRepository activiteRepository,
        ILivreRepository livreRepository)
    {
        _empruntService = empruntService;
        _participationService = participationService;
        _evaluationService = evaluationService;
        _usagerRepository = usagerRepository;
        _activiteRepository = activiteRepository;
        _livreRepository = livreRepository;
        InitializeComponent();
        ChargerDonnees();
    }

    private void InitializeComponent()
    {
        this.tabControl = new TabControl();
        this.dgvEmpruntsUsager = new DataGridView();
        this.dgvParticipations = new DataGridView();
        this.dgvEvaluations = new DataGridView();
        this.cmbUsager = new ComboBox();
        this.cmbActivite = new ComboBox();
        this.cmbLivre = new ComboBox();
        this.btnFermer = new Button();

        var tabEmprunts = new TabPage("Emprunts par Usager");
        var tabParticipations = new TabPage("Participations");
        var tabEvaluations = new TabPage("Évaluations");

        this.cmbUsager.Location = new System.Drawing.Point(12, 12);
        this.cmbUsager.Size = new System.Drawing.Size(300, 27);
        this.cmbUsager.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbUsager.SelectedIndexChanged += CmbUsager_SelectedIndexChanged;

        this.dgvEmpruntsUsager.Location = new System.Drawing.Point(12, 50);
        this.dgvEmpruntsUsager.Size = new System.Drawing.Size(900, 350);
        this.dgvEmpruntsUsager.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvEmpruntsUsager.ReadOnly = true;

        this.lblMessageEmprunts = new Label();
        this.lblMessageEmprunts.Location = new System.Drawing.Point(12, 200);
        this.lblMessageEmprunts.Size = new System.Drawing.Size(900, 50);
        this.lblMessageEmprunts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblMessageEmprunts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic);
        this.lblMessageEmprunts.ForeColor = System.Drawing.Color.Gray;
        this.lblMessageEmprunts.Visible = false;

        tabEmprunts.Controls.Add(this.cmbUsager);
        tabEmprunts.Controls.Add(this.dgvEmpruntsUsager);
        tabEmprunts.Controls.Add(this.lblMessageEmprunts);

        this.cmbActivite.Location = new System.Drawing.Point(12, 12);
        this.cmbActivite.Size = new System.Drawing.Size(300, 27);
        this.cmbActivite.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbActivite.SelectedIndexChanged += CmbActivite_SelectedIndexChanged;

        this.dgvParticipations.Location = new System.Drawing.Point(12, 50);
        this.dgvParticipations.Size = new System.Drawing.Size(900, 350);
        this.dgvParticipations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvParticipations.ReadOnly = true;

        this.lblMessageParticipations = new Label();
        this.lblMessageParticipations.Location = new System.Drawing.Point(12, 200);
        this.lblMessageParticipations.Size = new System.Drawing.Size(900, 50);
        this.lblMessageParticipations.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblMessageParticipations.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic);
        this.lblMessageParticipations.ForeColor = System.Drawing.Color.Gray;
        this.lblMessageParticipations.Visible = false;

        tabParticipations.Controls.Add(this.cmbActivite);
        tabParticipations.Controls.Add(this.dgvParticipations);
        tabParticipations.Controls.Add(this.lblMessageParticipations);

        this.cmbLivre.Location = new System.Drawing.Point(12, 12);
        this.cmbLivre.Size = new System.Drawing.Size(300, 27);
        this.cmbLivre.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbLivre.SelectedIndexChanged += CmbLivre_SelectedIndexChanged;

        this.dgvEvaluations.Location = new System.Drawing.Point(12, 50);
        this.dgvEvaluations.Size = new System.Drawing.Size(900, 300);
        this.dgvEvaluations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvEvaluations.ReadOnly = true;

        this.lblMoyenneEvaluation = new Label();
        this.lblMoyenneEvaluation.Location = new System.Drawing.Point(12, 360);
        this.lblMoyenneEvaluation.Size = new System.Drawing.Size(900, 30);
        this.lblMoyenneEvaluation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblMoyenneEvaluation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
        this.lblMoyenneEvaluation.ForeColor = System.Drawing.Color.DarkBlue;
        this.lblMoyenneEvaluation.Visible = false;

        this.lblMessageEvaluations = new Label();
        this.lblMessageEvaluations.Location = new System.Drawing.Point(12, 200);
        this.lblMessageEvaluations.Size = new System.Drawing.Size(900, 50);
        this.lblMessageEvaluations.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblMessageEvaluations.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic);
        this.lblMessageEvaluations.ForeColor = System.Drawing.Color.Gray;
        this.lblMessageEvaluations.Visible = false;

        tabEvaluations.Controls.Add(this.cmbLivre);
        tabEvaluations.Controls.Add(this.dgvEvaluations);
        tabEvaluations.Controls.Add(this.lblMoyenneEvaluation);
        tabEvaluations.Controls.Add(this.lblMessageEvaluations);

        this.tabControl.TabPages.Add(tabEmprunts);
        this.tabControl.TabPages.Add(tabParticipations);
        this.tabControl.TabPages.Add(tabEvaluations);
        this.tabControl.Location = new System.Drawing.Point(12, 12);
        this.tabControl.Size = new System.Drawing.Size(924, 420);

        this.btnFermer.Location = new System.Drawing.Point(836, 440);
        this.btnFermer.Size = new System.Drawing.Size(100, 30);
        this.btnFermer.Text = "Fermer";
        this.btnFermer.Click += BtnFermer_Click;

        this.ClientSize = new System.Drawing.Size(948, 482);
        this.Controls.Add(this.tabControl);
        this.Controls.Add(this.btnFermer);
        this.Text = "Rapports";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
    }

    private void ChargerDonnees()
    {
        if (_usagerRepository != null)
        {
            var usagers = _usagerRepository.GetAll().ToList();
            if (usagers.Count > 0)
            {
                cmbUsager.DataSource = usagers;
                cmbUsager.DisplayMember = "NomComplet";
                cmbUsager.ValueMember = "Id";
            }
            else
            {
                dgvEmpruntsUsager.Visible = false;
                lblMessageEmprunts.Text = "Pour aujourd'hui, c'est calme...\n\nAucun usager enregistré dans le système.";
                lblMessageEmprunts.Visible = true;
            }
        }

        if (_activiteRepository != null)
        {
            var activites = _activiteRepository.GetAll().ToList();
            if (activites.Count > 0)
            {
                cmbActivite.DataSource = activites;
                cmbActivite.DisplayMember = "Titre";
                cmbActivite.ValueMember = "Id";
            }
            else
            {
                dgvParticipations.Visible = false;
                lblMessageParticipations.Text = "Pour aujourd'hui, c'est calme...\n\nAucune activité enregistrée dans le système.";
                lblMessageParticipations.Visible = true;
            }
        }

        if (_livreRepository != null)
        {
            var livres = _livreRepository.GetAll().ToList();
            if (livres.Count > 0)
            {
                cmbLivre.DataSource = livres;
                cmbLivre.DisplayMember = "Titre";
                cmbLivre.ValueMember = "Id";
            }
            else
            {
                dgvEvaluations.Visible = false;
                lblMoyenneEvaluation.Visible = false;
                lblMessageEvaluations.Text = "Pour aujourd'hui, c'est calme...\n\nAucun livre enregistré dans le système.";
                lblMessageEvaluations.Visible = true;
            }
        }
    }

    private void CmbUsager_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbUsager.SelectedItem == null) return;
        var usager = cmbUsager.SelectedItem as Usager;
        if (usager == null) return;
        var usagerId = usager.Id;
        var emprunts = _empruntService.GetEmpruntsParUsager(usagerId).ToList();
        
        if (emprunts.Count == 0)
        {
            dgvEmpruntsUsager.DataSource = null;
            dgvEmpruntsUsager.Visible = false;
            lblMessageEmprunts.Text = "Pour aujourd'hui, c'est calme...\n\nCet usager n'a aucun emprunt enregistré.";
            lblMessageEmprunts.Visible = true;
        }
        else
        {
            dgvEmpruntsUsager.DataSource = emprunts.Select(e => new
            {
                e.Id,
                Livre = e.Livre.Titre,
                e.DateEmprunt,
                e.DateRetourPrevue,
                e.DateRetourEffective,
                e.Etat,
                e.Penalite
            }).ToList();
            dgvEmpruntsUsager.Visible = true;
            lblMessageEmprunts.Visible = false;
        }
    }

    private void CmbActivite_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbActivite.SelectedItem == null) return;
        var activite = cmbActivite.SelectedItem as Activite;
        if (activite == null) return;
        var activiteId = activite.Id;
        var participations = _participationService.GetParticipationsParActivite(activiteId).ToList();
        
        if (participations.Count == 0)
        {
            dgvParticipations.DataSource = null;
            dgvParticipations.Visible = false;
            lblMessageParticipations.Text = "Pour aujourd'hui, c'est calme...\n\nAucune participation enregistrée pour cette activité.";
            lblMessageParticipations.Visible = true;
        }
        else
        {
            dgvParticipations.DataSource = participations.Select(p => new
            {
                p.Id,
                Usager = $"{p.Usager.Prenom} {p.Usager.Nom}",
                p.DateInscription,
                Present = p.EstPresent ? "Oui" : "Non"
            }).ToList();
            dgvParticipations.Visible = true;
            lblMessageParticipations.Visible = false;
        }
    }

    private void CmbLivre_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbLivre.SelectedItem == null) return;
        var livre = cmbLivre.SelectedItem as Livre;
        if (livre == null) return;
        var livreId = livre.Id;
        var evaluations = _evaluationService.GetEvaluationsParLivre(livreId).ToList();
        var moyenne = _evaluationService.GetMoyenneEvaluation(livreId);
        
        if (evaluations.Count == 0)
        {
            dgvEvaluations.DataSource = null;
            dgvEvaluations.Visible = false;
            lblMoyenneEvaluation.Visible = false;
            lblMessageEvaluations.Text = "Pour aujourd'hui, c'est calme...\n\nCe livre n'a reçu aucune évaluation pour le moment.";
            lblMessageEvaluations.Visible = true;
        }
        else
        {
            dgvEvaluations.DataSource = evaluations.Select(e => new
            {
                e.Id,
                Usager = $"{e.Usager.Prenom} {e.Usager.Nom}",
                e.Note,
                e.Commentaire,
                e.DateEvaluation
            }).ToList();
            dgvEvaluations.Visible = true;
            lblMessageEvaluations.Visible = false;
            
            // Afficher la moyenne
            if (moyenne > 0)
            {
                lblMoyenneEvaluation.Text = $"Note moyenne : {moyenne:F2} / 5.0 ({evaluations.Count} évaluation(s))";
                lblMoyenneEvaluation.Visible = true;
            }
            else
            {
                lblMoyenneEvaluation.Visible = false;
            }
        }
    }

    private void BtnFermer_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

