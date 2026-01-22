namespace BibliothequeApp.Presentation;

partial class FormPrincipal
{
    private System.ComponentModel.IContainer components = null;
    private Button btnLivres;
    private Button btnUsagers;
    private Button btnEmprunts;
    private Button btnActivites;
    private Button btnMateriel;
    private Button btnRapports;
    private Label lblTitre;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.btnLivres = new Button();
        this.btnUsagers = new Button();
        this.btnEmprunts = new Button();
        this.btnActivites = new Button();
        this.btnMateriel = new Button();
        this.btnRapports = new Button();
        this.lblTitre = new Label();
        this.SuspendLayout();

        this.lblTitre.AutoSize = true;
        this.lblTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
        this.lblTitre.Location = new System.Drawing.Point(250, 30);
        this.lblTitre.Size = new System.Drawing.Size(200, 31);
        this.lblTitre.Text = "Gestion de Bibliothèque";
        this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        this.btnLivres.Location = new System.Drawing.Point(100, 100);
        this.btnLivres.Size = new System.Drawing.Size(200, 50);
        this.btnLivres.Text = "Livres";
        this.btnLivres.Click += new EventHandler(this.btnLivres_Click);

        this.btnUsagers.Location = new System.Drawing.Point(400, 100);
        this.btnUsagers.Size = new System.Drawing.Size(200, 50);
        this.btnUsagers.Text = "Usagers";
        this.btnUsagers.Click += new EventHandler(this.btnUsagers_Click);

        this.btnEmprunts.Location = new System.Drawing.Point(100, 180);
        this.btnEmprunts.Size = new System.Drawing.Size(200, 50);
        this.btnEmprunts.Text = "Emprunts";
        this.btnEmprunts.Click += new EventHandler(this.btnEmprunts_Click);

        this.btnActivites.Location = new System.Drawing.Point(400, 180);
        this.btnActivites.Size = new System.Drawing.Size(200, 50);
        this.btnActivites.Text = "Activités";
        this.btnActivites.Click += new EventHandler(this.btnActivites_Click);

        this.btnMateriel.Location = new System.Drawing.Point(100, 260);
        this.btnMateriel.Size = new System.Drawing.Size(200, 50);
        this.btnMateriel.Text = "Matériel";
        this.btnMateriel.Click += new EventHandler(this.btnMateriel_Click);

        this.btnRapports.Location = new System.Drawing.Point(400, 260);
        this.btnRapports.Size = new System.Drawing.Size(200, 50);
        this.btnRapports.Text = "Rapports";
        this.btnRapports.Click += new EventHandler(this.btnRapports_Click);

        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(700, 400);
        this.Controls.Add(this.lblTitre);
        this.Controls.Add(this.btnLivres);
        this.Controls.Add(this.btnUsagers);
        this.Controls.Add(this.btnEmprunts);
        this.Controls.Add(this.btnActivites);
        this.Controls.Add(this.btnMateriel);
        this.Controls.Add(this.btnRapports);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "FormPrincipal";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Gestion de Bibliothèque";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

