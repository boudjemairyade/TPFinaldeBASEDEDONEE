namespace BibliothequeApp.Domain.Entities;

public class LivreCategorie
{
    public int LivreId { get; set; }
    public int CategorieId { get; set; }
    
    public virtual Livre Livre { get; set; } = null!;
    public virtual Categorie Categorie { get; set; } = null!;
}

