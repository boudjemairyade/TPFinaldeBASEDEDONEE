using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using BibliothequeApp.Data;
using BibliothequeApp.Data.Repositories;
using BibliothequeApp.Business.Services;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Presentation;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        ConfigureServices(services);

        var serviceProvider = services.BuildServiceProvider();

        if (args.Length > 0 && args[0] == "--seed")
        {
            SeedDatabase(serviceProvider);
            return;
        }

        var mainForm = serviceProvider.GetRequiredService<FormPrincipal>();
        Application.Run(mainForm);
    }

    static void SeedDatabase(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BibliothequeContext>();
        
        try
        {
            if (!context.Database.CanConnect())
            {
                Console.WriteLine("ERREUR: Impossible de se connecter à la base de données.");
                Console.WriteLine("Vérifiez que:");
                Console.WriteLine("1. MySQL Server est démarré");
                Console.WriteLine("2. La base de données BibliothequeDB existe");
                Console.WriteLine("3. Les tables ont été créées (exécutez CREER_TABLES.bat d'abord)");
                Console.WriteLine("\nAppuyez sur une touche pour quitter...");
                Console.ReadKey();
                return;
            }
            
            DbSeeder.Seed(context);
            
            Console.WriteLine("\nAppuyez sur une touche pour quitter...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors du remplissage: {ex.Message}");
            Console.WriteLine($"\nDétails: {ex}");
            Console.WriteLine("\nAppuyez sur une touche pour quitter...");
            Console.ReadKey();
        }
    }

    static void ConfigureServices(IServiceCollection services)
    {
        // Modifiez le mot de passe MySQL si nécessaire
        var connectionString = "Server=localhost;Port=3306;Database=BibliothequeDB;User=root;Password=;";

        services.AddDbContext<BibliothequeContext>(options =>
        {
            options.UseMySql(connectionString, 
                new MySqlServerVersion(new Version(8, 0, 0)));
            
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
        });

        services.AddScoped<ILivreRepository, LivreRepository>();
        services.AddScoped<IUsagerRepository, UsagerRepository>();
        services.AddScoped<IEmpruntRepository, EmpruntRepository>();
        services.AddScoped<IActiviteRepository, ActiviteRepository>();
        services.AddScoped<IParticipationRepository, ParticipationRepository>();
        services.AddScoped<IMaterielRepository, MaterielRepository>();
        services.AddScoped<IEvaluationRepository, EvaluationRepository>();
        services.AddScoped<IRepository<Auteur>, Repository<Auteur>>();
        services.AddScoped<IRepository<Categorie>, Repository<Categorie>>();
        services.AddScoped<IRepository<TypeUsager>, Repository<TypeUsager>>();
        services.AddScoped<IRepository<RoleEmploye>, Repository<RoleEmploye>>();
        services.AddScoped<IRepository<Employe>, Repository<Employe>>();
        services.AddScoped<IRepository<LivreAuteur>, Repository<LivreAuteur>>();
        services.AddScoped<IRepository<LivreCategorie>, Repository<LivreCategorie>>();
        services.AddScoped<IRepository<Reservation>, Repository<Reservation>>();
        services.AddScoped<IRepository<EmpruntMateriel>, Repository<EmpruntMateriel>>();

        services.AddScoped<ILivreService, LivreService>();
        services.AddScoped<IUsagerService, UsagerService>();
        services.AddScoped<IEmpruntService, EmpruntService>();
        services.AddScoped<IActiviteService, ActiviteService>();
        services.AddScoped<IParticipationService, ParticipationService>();
        services.AddScoped<IMaterielService, MaterielService>();
        services.AddScoped<IEvaluationService, EvaluationService>();

        services.AddScoped<FormPrincipal>();
        services.AddScoped<FormLivres>();
        services.AddScoped<FormUsagers>();
        services.AddScoped<FormEmprunts>();
        services.AddScoped<FormActivites>();
        services.AddScoped<FormMateriel>();
        services.AddScoped<FormRapports>(sp => new FormRapports(
            sp.GetRequiredService<IEmpruntService>(),
            sp.GetRequiredService<IParticipationService>(),
            sp.GetRequiredService<IEvaluationService>(),
            sp.GetRequiredService<IUsagerRepository>(),
            sp.GetRequiredService<IActiviteRepository>(),
            sp.GetRequiredService<ILivreRepository>()));
    }
}
