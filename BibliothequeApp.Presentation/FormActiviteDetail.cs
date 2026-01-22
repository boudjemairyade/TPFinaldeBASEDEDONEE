using BibliothequeApp.Business.Services;
using BibliothequeApp.Data.Repositories;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormActiviteDetail : Form
{
    private readonly IActiviteService _activiteService;
    private readonly IRepository<Employe> _employeRepository;
    private readonly Activite? _activite;
    private TextBox txtTitre;
    private ComboBox cmbType;
    private DateTimePicker dtpDateActivite;
    private NumericUpDown numCapaciteMax;
    private ComboBox cmbEmploye;
    private TextBox txtDescription;
    private Button btnEnregistrer;
    private Button btnAnnuler;

    public FormActiviteDetail(IActiviteService activiteService, IRepository<Employe> employeRepository, Activite? activite)
    {
        _activiteService = activiteService;
        _employeRepository = employeRepository;
        _activite = activite;
        InitializeComponent();
        ChargerEmployes();
        if (_activite != null)
        {
            ChargerDonnees();
        }
    }

    public FormActiviteDetail(IActiviteService activiteService, Activite? activite) : this(activiteService, null!, activite)
    {
    }

    private void InitializeComponent()
    {
        var lblTitre = new Label { Text = "Titre:", Location = new System.Drawing.Point(12, 15), Size = new System.Drawing.Size(100, 20) };
        this.txtTitre = new TextBox { Location = new System.Drawing.Point(120, 12), Size = new System.Drawing.Size(300, 27) };

        var lblType = new Label { Text = "Type:", Location = new System.Drawing.Point(12, 50), Size = new System.Drawing.Size(100, 20) };
        this.cmbType = new ComboBox { Location = new System.Drawing.Point(120, 47), Size = new System.Drawing.Size(200, 27) };
        this.cmbType.Items.AddRange(new object[] { "Concours", "Événement" });
        this.cmbType.SelectedIndex = 0;

        var lblDate = new Label { Text = "Date:", Location = new System.Drawing.Point(12, 85), Size = new System.Drawing.Size(100, 20) };
        this.dtpDateActivite = new DateTimePicker { Location = new System.Drawing.Point(120, 82), Size = new System.Drawing.Size(200, 27) };

        var lblCapacite = new Label { Text = "Capacité max:", Location = new System.Drawing.Point(12, 120), Size = new System.Drawing.Size(100, 20) };
        this.numCapaciteMax = new NumericUpDown { Location = new System.Drawing.Point(120, 117), Size = new System.Drawing.Size(100, 27), Minimum = 1, Maximum = 1000, Value = 50 };

        var lblEmploye = new Label { Text = "Organisateur:", Location = new System.Drawing.Point(12, 155), Size = new System.Drawing.Size(100, 20) };
        this.cmbEmploye = new ComboBox { Location = new System.Drawing.Point(120, 152), Size = new System.Drawing.Size(200, 27), DropDownStyle = ComboBoxStyle.DropDownList };

        var lblDescription = new Label { Text = "Description:", Location = new System.Drawing.Point(12, 190), Size = new System.Drawing.Size(100, 20) };
        this.txtDescription = new TextBox { Location = new System.Drawing.Point(120, 187), Size = new System.Drawing.Size(300, 100), Multiline = true };

        this.btnEnregistrer = new Button { Text = "Enregistrer", Location = new System.Drawing.Point(120, 300), Size = new System.Drawing.Size(100, 30) };
        this.btnEnregistrer.Click += BtnEnregistrer_Click;

        this.btnAnnuler = new Button { Text = "Annuler", Location = new System.Drawing.Point(230, 300), Size = new System.Drawing.Size(100, 30) };
        this.btnAnnuler.Click += BtnAnnuler_Click;

        this.ClientSize = new System.Drawing.Size(450, 350);
        this.Controls.AddRange(new Control[] { lblTitre, txtTitre, lblType, cmbType, lblDate, dtpDateActivite, lblCapacite, numCapaciteMax, lblEmploye, cmbEmploye, lblDescription, txtDescription, btnEnregistrer, btnAnnuler });
        this.Text = _activite == null ? "Nouvelle Activité" : "Modifier Activité";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
    }

    private void ChargerEmployes()
    {
        if (_employeRepository == null)
        {
            cmbEmploye.Items.Add("Aucun employé disponible");
            return;
        }
        var employes = _employeRepository.GetAll().ToList();
        cmbEmploye.DataSource = employes;
        cmbEmploye.DisplayMember = "NomComplet";
        cmbEmploye.ValueMember = "Id";
    }

    private void ChargerDonnees()
    {
        if (_activite == null) return;
        txtTitre.Text = _activite.Titre;
        cmbType.Text = _activite.Type;
        dtpDateActivite.Value = _activite.DateActivite;
        numCapaciteMax.Value = _activite.CapaciteMax;
        txtDescription.Text = _activite.Description ?? "";
        if (cmbEmploye.Items.Count > 0)
            cmbEmploye.SelectedValue = _activite.EmployeId;
    }

    private void BtnEnregistrer_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitre.Text))
        {
            MessageBox.Show("Le titre est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (_activite == null)
        {
            var nouvelleActivite = new Activite
            {
                Titre = txtTitre.Text,
                Type = cmbType.Text,
                DateActivite = dtpDateActivite.Value,
                CapaciteMax = (int)numCapaciteMax.Value,
                Description = txtDescription.Text,
                EmployeId = cmbEmploye.SelectedValue != null ? (int)cmbEmploye.SelectedValue : 1
            };
            _activiteService.AddActivite(nouvelleActivite);
        }
        else
        {
            _activite.Titre = txtTitre.Text;
            _activite.Type = cmbType.Text;
            _activite.DateActivite = dtpDateActivite.Value;
            _activite.CapaciteMax = (int)numCapaciteMax.Value;
            _activite.Description = txtDescription.Text;
            _activite.EmployeId = (int)cmbEmploye.SelectedValue;
            _activiteService.UpdateActivite(_activite);
        }

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void BtnAnnuler_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

