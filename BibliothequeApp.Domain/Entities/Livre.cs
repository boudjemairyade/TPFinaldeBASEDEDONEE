namespace BibliothequeApp.Domain.Entities;

public class Livre
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public int QuantiteExemplaires { get; set; }
    public DateTime? DatePublication { get; set; }
    public string? Description { get; set; }
    
    public virtual ICollection<LivreAuteur> LivreAuteurs { get; set; } = new List<LivreAuteur>();
    public virtual ICollection<LivreCategorie> LivreCategories { get; set; } = new List<LivreCategorie>();
    public virtual ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
}

