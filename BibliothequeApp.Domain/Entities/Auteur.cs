namespace BibliothequeApp.Domain.Entities;

public class Auteur
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateTime? DateNaissance { get; set; }
    public string? Nationalite { get; set; }
    
    public virtual ICollection<LivreAuteur> LivreAuteurs { get; set; } = new List<LivreAuteur>();
}

