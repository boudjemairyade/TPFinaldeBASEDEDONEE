namespace BibliothequeApp.Domain.Entities;

public class Categorie
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public virtual ICollection<LivreCategorie> LivreCategories { get; set; } = new List<LivreCategorie>();
}

