using BibliothequeApp.Business.Services;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormMateriel : Form
{
    private readonly IMaterielService _materielService;
    private DataGridView dgvMateriel;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnFermer;

    public FormMateriel(IMaterielService materielService)
    {
        _materielService = materielService;
        InitializeComponent();
        ChargerMateriel();
    }

    private void InitializeComponent()
    {
        this.dgvMateriel = new DataGridView();
        this.btnAjouter = new Button();
        this.btnModifier = new Button();
        this.btnSupprimer = new Button();
        this.btnFermer = new Button();

        this.SuspendLayout();

        this.dgvMateriel.Location = new System.Drawing.Point(12, 12);
        this.dgvMateriel.Size = new System.Drawing.Size(900, 400);
        this.dgvMateriel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvMateriel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvMateriel.MultiSelect = false;
        this.dgvMateriel.ReadOnly = true;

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
        this.Controls.Add(this.dgvMateriel);
        this.Controls.Add(this.btnAjouter);
        this.Controls.Add(this.btnModifier);
        this.Controls.Add(this.btnSupprimer);
        this.Controls.Add(this.btnFermer);
        this.Text = "Gestion du Matériel";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;

        this.ResumeLayout(false);
    }

    private void ChargerMateriel()
    {
        var materiels = _materielService.GetAllMateriels().ToList();
        dgvMateriel.DataSource = materiels.Select(m => new
        {
            m.Id,
            m.Nom,
            m.Type,
            m.NumeroSerie,
            m.Etat,
            Disponible = m.EstDisponible ? "Oui" : "Non"
        }).ToList();
    }

    private void BtnAjouter_Click(object? sender, EventArgs e)
    {
        var form = new FormMaterielDetail(_materielService, null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            ChargerMateriel();
        }
    }

    private void BtnModifier_Click(object? sender, EventArgs e)
    {
        if (dgvMateriel.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner un matériel à modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var id = (int)dgvMateriel.SelectedRows[0].Cells[0].Value;
        var materiel = _materielService.GetMaterielById(id);
        if (materiel != null)
        {
            var form = new FormMaterielDetail(_materielService, materiel);
            if (form.ShowDialog() == DialogResult.OK)
            {
                ChargerMateriel();
            }
        }
    }

    private void BtnSupprimer_Click(object? sender, EventArgs e)
    {
        if (dgvMateriel.SelectedRows.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner un matériel à supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce matériel ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            var id = (int)dgvMateriel.SelectedRows[0].Cells[0].Value;
            _materielService.DeleteMateriel(id);
            ChargerMateriel();
        }
    }

    private void BtnFermer_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

