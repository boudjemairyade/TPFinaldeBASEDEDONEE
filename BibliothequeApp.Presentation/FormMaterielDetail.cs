using BibliothequeApp.Business.Services;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormMaterielDetail : Form
{
    private readonly IMaterielService _materielService;
    private readonly Materiel? _materiel;
    private TextBox txtNom;
    private ComboBox cmbType;
    private TextBox txtNumeroSerie;
    private TextBox txtEtat;
    private CheckBox chkDisponible;
    private TextBox txtDescription;
    private Button btnEnregistrer;
    private Button btnAnnuler;

    public FormMaterielDetail(IMaterielService materielService, Materiel? materiel)
    {
        _materielService = materielService;
        _materiel = materiel;
        InitializeComponent();
        if (_materiel != null)
        {
            ChargerDonnees();
        }
    }

    private void InitializeComponent()
    {
        var lblNom = new Label { Text = "Nom:", Location = new System.Drawing.Point(12, 15), Size = new System.Drawing.Size(100, 20) };
        this.txtNom = new TextBox { Location = new System.Drawing.Point(120, 12), Size = new System.Drawing.Size(300, 27) };

        var lblType = new Label { Text = "Type:", Location = new System.Drawing.Point(12, 50), Size = new System.Drawing.Size(100, 20) };
        this.cmbType = new ComboBox { Location = new System.Drawing.Point(120, 47), Size = new System.Drawing.Size(200, 27) };
        this.cmbType.Items.AddRange(new object[] { "Ordinateur portable", "Projecteur", "Tablette", "Autre" });
        this.cmbType.SelectedIndex = 0;

        var lblNumeroSerie = new Label { Text = "Numéro série:", Location = new System.Drawing.Point(12, 85), Size = new System.Drawing.Size(100, 20) };
        this.txtNumeroSerie = new TextBox { Location = new System.Drawing.Point(120, 82), Size = new System.Drawing.Size(300, 27) };

        var lblEtat = new Label { Text = "État:", Location = new System.Drawing.Point(12, 120), Size = new System.Drawing.Size(100, 20) };
        this.txtEtat = new TextBox { Location = new System.Drawing.Point(120, 117), Size = new System.Drawing.Size(300, 27) };

        this.chkDisponible = new CheckBox { Text = "Disponible", Location = new System.Drawing.Point(120, 155), Size = new System.Drawing.Size(100, 20), Checked = true };

        var lblDescription = new Label { Text = "Description:", Location = new System.Drawing.Point(12, 190), Size = new System.Drawing.Size(100, 20) };
        this.txtDescription = new TextBox { Location = new System.Drawing.Point(120, 187), Size = new System.Drawing.Size(300, 100), Multiline = true };

        this.btnEnregistrer = new Button { Text = "Enregistrer", Location = new System.Drawing.Point(120, 300), Size = new System.Drawing.Size(100, 30) };
        this.btnEnregistrer.Click += BtnEnregistrer_Click;

        this.btnAnnuler = new Button { Text = "Annuler", Location = new System.Drawing.Point(230, 300), Size = new System.Drawing.Size(100, 30) };
        this.btnAnnuler.Click += BtnAnnuler_Click;

        this.ClientSize = new System.Drawing.Size(450, 350);
        this.Controls.AddRange(new Control[] { lblNom, txtNom, lblType, cmbType, lblNumeroSerie, txtNumeroSerie, lblEtat, txtEtat, chkDisponible, lblDescription, txtDescription, btnEnregistrer, btnAnnuler });
        this.Text = _materiel == null ? "Nouveau Matériel" : "Modifier Matériel";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
    }

    private void ChargerDonnees()
    {
        if (_materiel == null) return;
        txtNom.Text = _materiel.Nom;
        cmbType.Text = _materiel.Type;
        txtNumeroSerie.Text = _materiel.NumeroSerie ?? "";
        txtEtat.Text = _materiel.Etat ?? "";
        chkDisponible.Checked = _materiel.EstDisponible;
        txtDescription.Text = _materiel.Description ?? "";
    }

    private void BtnEnregistrer_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNom.Text))
        {
            MessageBox.Show("Le nom est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (_materiel == null)
        {
            var nouveauMateriel = new Materiel
            {
                Nom = txtNom.Text,
                Type = cmbType.Text,
                NumeroSerie = txtNumeroSerie.Text,
                Etat = txtEtat.Text,
                EstDisponible = chkDisponible.Checked,
                Description = txtDescription.Text
            };
            _materielService.AddMateriel(nouveauMateriel);
        }
        else
        {
            _materiel.Nom = txtNom.Text;
            _materiel.Type = cmbType.Text;
            _materiel.NumeroSerie = txtNumeroSerie.Text;
            _materiel.Etat = txtEtat.Text;
            _materiel.EstDisponible = chkDisponible.Checked;
            _materiel.Description = txtDescription.Text;
            _materielService.UpdateMateriel(_materiel);
        }

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void BtnAnnuler_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

