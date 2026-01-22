using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace BibliothequeApp.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<BibliothequeContext>
{
    public BibliothequeContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BibliothequeContext>();
        
        // Modifiez le mot de passe MySQL si nécessaire
        var connectionString = "Server=localhost;Port=3306;Database=BibliothequeDB;User=root;Password=;";
        
        optionsBuilder.UseMySql(connectionString, 
            new MySqlServerVersion(new Version(8, 0, 0)),
            options => options.EnableRetryOnFailure());

        return new BibliothequeContext(optionsBuilder.Options);
    }
}
