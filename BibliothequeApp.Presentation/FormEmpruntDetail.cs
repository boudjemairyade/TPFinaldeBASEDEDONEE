using BibliothequeApp.Business.Services;
using BibliothequeApp.Data.Repositories;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

public partial class FormEmpruntDetail : Form
{
    private readonly IEmpruntService _empruntService;
    private readonly IUsagerRepository _usagerRepository;
    private readonly ILivreRepository _livreRepository;
    private readonly Emprunt? _emprunt;
    private ComboBox cmbUsager;
    private ComboBox cmbLivre;
    private DateTimePicker dtpDateRetourPrevue;
    private Button btnEnregistrer;
    private Button btnAnnuler;

    public FormEmpruntDetail(IEmpruntService empruntService, IUsagerRepository usagerRepository, ILivreRepository livreRepository, Emprunt? emprunt)
    {
        _empruntService = empruntService;
        _usagerRepository = usagerRepository;
        _livreRepository = livreRepository;
        _emprunt = emprunt;
        InitializeComponent();
        ChargerUsagers();
        ChargerLivres();
        if (_emprunt != null)
        {
            ChargerDonnees();
        }
    }

    public FormEmpruntDetail(IEmpruntService empruntService, Emprunt? emprunt) : this(empruntService, null!, null!, emprunt)
    {
    }

    private void InitializeComponent()
    {
        var lblUsager = new Label { Text = "Usager:", Location = new System.Drawing.Point(12, 15), Size = new System.Drawing.Size(100, 20) };
        this.cmbUsager = new ComboBox { Location = new System.Drawing.Point(120, 12), Size = new System.Drawing.Size(300, 27), DropDownStyle = ComboBoxStyle.DropDownList };

        var lblLivre = new Label { Text = "Livre:", Location = new System.Drawing.Point(12, 50), Size = new System.Drawing.Size(100, 20) };
        this.cmbLivre = new ComboBox { Location = new System.Drawing.Point(120, 47), Size = new System.Drawing.Size(300, 27), DropDownStyle = ComboBoxStyle.DropDownList };

        var lblDateRetour = new Label { Text = "Date retour prévue:", Location = new System.Drawing.Point(12, 85), Size = new System.Drawing.Size(100, 20) };
        this.dtpDateRetourPrevue = new DateTimePicker { Location = new System.Drawing.Point(120, 82), Size = new System.Drawing.Size(200, 27), Value = DateTime.Now.AddDays(14) };

        this.btnEnregistrer = new Button { Text = "Enregistrer", Location = new System.Drawing.Point(120, 120), Size = new System.Drawing.Size(100, 30) };
        this.btnEnregistrer.Click += BtnEnregistrer_Click;

        this.btnAnnuler = new Button { Text = "Annuler", Location = new System.Drawing.Point(230, 120), Size = new System.Drawing.Size(100, 30) };
        this.btnAnnuler.Click += BtnAnnuler_Click;

        this.ClientSize = new System.Drawing.Size(450, 170);
        this.Controls.AddRange(new Control[] { lblUsager, cmbUsager, lblLivre, cmbLivre, lblDateRetour, dtpDateRetourPrevue, btnEnregistrer, btnAnnuler });
        this.Text = _emprunt == null ? "Nouvel Emprunt" : "Modifier Emprunt";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
    }

    private void ChargerUsagers()
    {
        if (_usagerRepository == null)
        {
            cmbUsager.Items.Add("Aucun usager disponible");
            return;
        }
        var usagers = _usagerRepository.GetUsagersActifs().ToList();
        cmbUsager.DataSource = usagers;
        cmbUsager.DisplayMember = "NomComplet";
        cmbUsager.ValueMember = "Id";
    }

    private void ChargerLivres()
    {
        if (_livreRepository == null)
        {
            cmbLivre.Items.Add("Aucun livre disponible");
            return;
        }
        var livres = _livreRepository.RechercherDisponibles().ToList();
        cmbLivre.DataSource = livres;
        cmbLivre.DisplayMember = "Titre";
        cmbLivre.ValueMember = "Id";
    }

    private void ChargerDonnees()
    {
        if (_emprunt == null) return;
        if (cmbUsager.Items.Count > 0)
            cmbUsager.SelectedValue = _emprunt.UsagerId;
        if (cmbLivre.Items.Count > 0)
            cmbLivre.SelectedValue = _emprunt.LivreId;
        dtpDateRetourPrevue.Value = _emprunt.DateRetourPrevue;
    }

    private void BtnEnregistrer_Click(object? sender, EventArgs e)
    {
        if (cmbUsager.SelectedValue == null || cmbLivre.SelectedValue == null)
        {
            MessageBox.Show("Veuillez sélectionner un usager et un livre.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            if (_emprunt == null)
            {
                var nouvelEmprunt = new Emprunt
                {
                    UsagerId = (int)cmbUsager.SelectedValue,
                    LivreId = (int)cmbLivre.SelectedValue,
                    DateEmprunt = DateTime.Now,
                    DateRetourPrevue = dtpDateRetourPrevue.Value
                };
                _empruntService.AddEmprunt(nouvelEmprunt);
            }
            else
            {
                _emprunt.UsagerId = (int)cmbUsager.SelectedValue;
                _emprunt.LivreId = (int)cmbLivre.SelectedValue;
                _emprunt.DateRetourPrevue = dtpDateRetourPrevue.Value;
                _empruntService.UpdateEmprunt(_emprunt);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAnnuler_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}

