using Microsoft.Extensions.DependencyInjection;

namespace BibliothequeApp.Presentation;

public partial class FormPrincipal : Form
{
    private readonly IServiceProvider _serviceProvider;

    public FormPrincipal(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
    }

    private void btnLivres_Click(object sender, EventArgs e)
    {
        var form = _serviceProvider.GetRequiredService<FormLivres>();
        form.ShowDialog();
    }

    private void btnUsagers_Click(object sender, EventArgs e)
    {
        var form = _serviceProvider.GetRequiredService<FormUsagers>();
        form.ShowDialog();
    }

    private void btnEmprunts_Click(object sender, EventArgs e)
    {
        var form = _serviceProvider.GetRequiredService<FormEmprunts>();
        form.ShowDialog();
    }

    private void btnActivites_Click(object sender, EventArgs e)
    {
        var form = _serviceProvider.GetRequiredService<FormActivites>();
        form.ShowDialog();
    }

    private void btnMateriel_Click(object sender, EventArgs e)
    {
        var form = _serviceProvider.GetRequiredService<FormMateriel>();
        form.ShowDialog();
    }

    private void btnRapports_Click(object sender, EventArgs e)
    {
        var form = _serviceProvider.GetRequiredService<FormRapports>();
        form.ShowDialog();
    }
}

