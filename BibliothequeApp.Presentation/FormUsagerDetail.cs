using BibliothequeApp.Business.Services;
using BibliothequeApp.Data.Repositories;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormUsagerDetail : Form
{
    private readonly IUsagerService _usagerService;
    private readonly IRepository<TypeUsager> _typeUsagerRepository;
    private readonly Usager? _usager;
    private TextBox txtNom;
    private TextBox txtPrenom;
    private TextBox txtEmail;
    private TextBox txtTelephone;
    private TextBox txtAdresse;
    private ComboBox cmbTypeUsager;
    private CheckBox chkEstActif;
    private Button btnEnregistrer;
    private Button btnAnnuler;

    public FormUsagerDetail(IUsagerService usagerService, IRepository<TypeUsager> typeUsagerRepository, Usager? usager)
    {
        _usagerService = usagerService;
        _typeUsagerRepository = typeUsagerRepository;
        _usager = usager;
        InitializeComponent();
        ChargerTypesUsager();
        if (_usager != null)
        {
            ChargerDonnees();
        }
    }

    public FormUsagerDetail(IUsagerService usagerService, Usager? usager)
    {
        _usagerService = usagerService;
        _typeUsagerRepository = null!;
        _usager = usager;
        InitializeComponent();
        if (_usager != null)
        {
            ChargerDonnees();
        }
    }

    private void InitializeComponent()
    {
        var lblNom = new Label { Text = "Nom:", Location = new System.Drawing.Point(12, 15), Size = new System.Drawing.Size(100, 20) };
        this.txtNom = new TextBox { Location = new System.Drawing.Point(120, 12), Size = new System.Drawing.Size(300, 27) };

        var lblPrenom = new Label { Text = "Prénom:", Location = new System.Drawing.Point(12, 50), Size = new System.Drawing.Size(100, 20) };
        this.txtPrenom = new TextBox { Location = new System.Drawing.Point(120, 47), Size = new System.Drawing.Size(300, 27) };

        var lblEmail = new Label { Text = "Email:", Location = new System.Drawing.Point(12, 85), Size = new System.Drawing.Size(100, 20) };
        this.txtEmail = new TextBox { Location = new System.Drawing.Point(120, 82), Size = new System.Drawing.Size(300, 27) };

        var lblTelephone = new Label { Text = "Téléphone:", Location = new System.Drawing.Point(12, 120), Size = new System.Drawing.Size(100, 20) };
        this.txtTelephone = new TextBox { Location = new System.Drawing.Point(120, 117), Size = new System.Drawing.Size(300, 27) };

        var lblAdresse = new Label { Text = "Adresse:", Location = new System.Drawing.Point(12, 155), Size = new System.Drawing.Size(100, 20) };
        this.txtAdresse = new TextBox { Location = new System.Drawing.Point(120, 152), Size = new System.Drawing.Size(300, 27) };

        var lblTypeUsager = new Label { Text = "Type:", Location = new System.Drawing.Point(12, 190), Size = new System.Drawing.Size(100, 20) };
        this.cmbTypeUsager = new ComboBox { Location = new System.Drawing.Point(120, 187), Size = new System.Drawing.Size(200, 27), DropDownStyle = ComboBoxStyle.DropDownList };

        this.chkEstActif = new CheckBox { Text = "Actif", Location = new System.Drawing.Point(120, 220), Size = new System.Drawing.Size(100, 20), Checked = true };

        this.btnEnregistrer = new Button { Text = "Enregistrer", Location = new System.Drawing.Point(120, 260), Size = new System.Drawing.Size(100, 30) };
        this.btnEnregistrer.Click += BtnEnregistrer_Click;

        this.btnAnnuler = new Button { Text = "Annuler", Location = new System.Drawing.Point(230, 260), Size = new System.Drawing.Size(100, 30) };
        this.btnAnnuler.Click += BtnAnnuler_Click;

        this.ClientSize = new System.Drawing.Size(450, 310);
        this.Controls.AddRange(new Control[] { lblNom, txtNom, lblPrenom, txtPrenom, lblEmail, txtEmail, lblTelephone, txtTelephone, lblAdresse, txtAdresse, lblTypeUsager, cmbTypeUsager, chkEstActif, btnEnregistrer, btnAnnuler });
        this.Text = _usager == null ? "Nouvel Usager" : "Modifier Usager";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
    }

    private void ChargerTypesUsager()
    {
        if (_typeUsagerRepository == null)
        {
            cmbTypeUsager.Items.AddRange(new object[] { "Étudiant", "Employé", "Externe" });
            cmbTypeUsager.SelectedIndex = 0;
            return;
        }
        var types = _typeUsagerRepository.GetAll().ToList();
        cmbTypeUsager.DataSource = types;
        cmbTypeUsager.DisplayMember = "Nom";
        cmbTypeUsager.ValueMember = "Id";
        if (types.Any())
            cmbTypeUsager.SelectedIndex = 0;
    }

    private void ChargerDonnees()
    {
        if (_usager == null) return;
        txtNom.Text = _usager.Nom;
        txtPrenom.Text = _usager.Prenom;
        txtEmail.Text = _usager.Email;
        txtTelephone.Text = _usager.Telephone ?? "";
        txtAdresse.Text = _usager.Adresse ?? "";
        chkEstActif.Checked = _usager.EstActif;
        if (cmbTypeUsager.Items.Count > 0)
            cmbTypeUsager.SelectedValue = _usager.TypeUsagerId;
    }

    private void BtnEnregistrer_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            MessageBox.Show("Le nom, prénom et email sont obligatoires.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (_usager == null)
        {
            var nouvelUsager = new Usager
            {
                Nom = txtNom.Text,
                Prenom = txtPrenom.Text,
                Email = txtEmail.Text,
                Telephone = txtTelephone.Text,
                Adresse = txtAdresse.Text,
                EstActif = chkEstActif.Checked,
                TypeUsagerId = cmbTypeUsager.SelectedValue != null ? (int)cmbTypeUsager.SelectedValue : 1
            };
            _usagerService.AddUsager(nouvelUsager);
        }
        else
        {
            _usager.Nom = txtNom.Text;
            _usager.Prenom = txtPrenom.Text;
            _usager.Email = txtEmail.Text;
            _usager.Telephone = txtTelephone.Text;
            _usager.Adresse = txtAdresse.Text;
            _usager.EstActif = chkEstActif.Checked;
            _usager.TypeUsagerId = cmbTypeUsager.SelectedValue != null ? (int)cmbTypeUsager.SelectedValue : _usager.TypeUsagerId;
            _usagerService.UpdateUsager(_usager);
        }

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void BtnAnnuler_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

