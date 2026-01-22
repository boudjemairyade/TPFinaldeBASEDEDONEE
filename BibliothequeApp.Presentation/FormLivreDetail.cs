using BibliothequeApp.Business.Services;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormLivreDetail : Form
{
    private readonly ILivreService _livreService;
    private readonly Livre? _livre;
    private TextBox txtTitre;
    private TextBox txtIsbn;
    private NumericUpDown numQuantite;
    private DateTimePicker dtpDatePublication;
    private TextBox txtDescription;
    private Button btnEnregistrer;
    private Button btnAnnuler;

    public FormLivreDetail(ILivreService livreService, Livre? livre)
    {
        _livreService = livreService;
        _livre = livre;
        InitializeComponent();
        if (_livre != null)
        {
            ChargerDonnees();
        }
    }

    private void InitializeComponent()
    {
        var lblTitre = new Label { Text = "Titre:", Location = new System.Drawing.Point(12, 15), Size = new System.Drawing.Size(100, 20) };
        this.txtTitre = new TextBox { Location = new System.Drawing.Point(120, 12), Size = new System.Drawing.Size(300, 27) };

        var lblIsbn = new Label { Text = "ISBN:", Location = new System.Drawing.Point(12, 50), Size = new System.Drawing.Size(100, 20) };
        this.txtIsbn = new TextBox { Location = new System.Drawing.Point(120, 47), Size = new System.Drawing.Size(300, 27) };

        var lblQuantite = new Label { Text = "Quantité:", Location = new System.Drawing.Point(12, 85), Size = new System.Drawing.Size(100, 20) };
        this.numQuantite = new NumericUpDown { Location = new System.Drawing.Point(120, 82), Size = new System.Drawing.Size(100, 27), Minimum = 0, Maximum = 1000 };

        var lblDatePublication = new Label { Text = "Date publication:", Location = new System.Drawing.Point(12, 120), Size = new System.Drawing.Size(100, 20) };
        this.dtpDatePublication = new DateTimePicker { Location = new System.Drawing.Point(120, 117), Size = new System.Drawing.Size(200, 27) };

        var lblDescription = new Label { Text = "Description:", Location = new System.Drawing.Point(12, 155), Size = new System.Drawing.Size(100, 20) };
        var txtDescription = new TextBox { Location = new System.Drawing.Point(120, 152), Size = new System.Drawing.Size(300, 100), Multiline = true };
        this.txtDescription = txtDescription;

        this.btnEnregistrer = new Button { Text = "Enregistrer", Location = new System.Drawing.Point(120, 270), Size = new System.Drawing.Size(100, 30) };
        this.btnEnregistrer.Click += BtnEnregistrer_Click;

        this.btnAnnuler = new Button { Text = "Annuler", Location = new System.Drawing.Point(230, 270), Size = new System.Drawing.Size(100, 30) };
        this.btnAnnuler.Click += BtnAnnuler_Click;

        this.ClientSize = new System.Drawing.Size(450, 320);
        this.Controls.AddRange(new Control[] { lblTitre, txtTitre, lblIsbn, txtIsbn, lblQuantite, numQuantite, lblDatePublication, dtpDatePublication, lblDescription, txtDescription, btnEnregistrer, btnAnnuler });
        this.Text = _livre == null ? "Nouveau Livre" : "Modifier Livre";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
    }

    private void ChargerDonnees()
    {
        if (_livre == null) return;
        txtTitre.Text = _livre.Titre;
        txtIsbn.Text = _livre.Isbn ?? "";
        numQuantite.Value = _livre.QuantiteExemplaires;
        if (_livre.DatePublication.HasValue)
            dtpDatePublication.Value = _livre.DatePublication.Value;
        txtDescription.Text = _livre.Description ?? "";
    }

    private void BtnEnregistrer_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitre.Text))
        {
            MessageBox.Show("Le titre est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (_livre == null)
        {
            var nouveauLivre = new Livre
            {
                Titre = txtTitre.Text,
                Isbn = txtIsbn.Text,
                QuantiteExemplaires = (int)numQuantite.Value,
                DatePublication = dtpDatePublication.Value,
                Description = txtDescription.Text
            };
            _livreService.AddLivre(nouveauLivre);
        }
        else
        {
            _livre.Titre = txtTitre.Text;
            _livre.Isbn = txtIsbn.Text;
            _livre.QuantiteExemplaires = (int)numQuantite.Value;
            _livre.DatePublication = dtpDatePublication.Value;
            _livre.Description = txtDescription.Text;
            _livreService.UpdateLivre(_livre);
        }

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void BtnAnnuler_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

