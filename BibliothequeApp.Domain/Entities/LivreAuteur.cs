namespace BibliothequeApp.Domain.Entities;

public class LivreAuteur
{
    public int LivreId { get; set; }
    public int AuteurId { get; set; }
    
    public virtual Livre Livre { get; set; } = null!;
    public virtual Auteur Auteur { get; set; } = null!;
}

