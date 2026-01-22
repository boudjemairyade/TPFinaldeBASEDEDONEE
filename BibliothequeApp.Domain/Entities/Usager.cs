namespace BibliothequeApp.Domain.Entities;

public class Usager
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public string? Adresse { get; set; }
    public bool EstActif { get; set; } = true;
    public DateTime DateInscription { get; set; } = DateTime.Now;
    public int TypeUsagerId { get; set; }
    
    public virtual TypeUsager TypeUsager { get; set; } = null!;
    public virtual ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public virtual ICollection<Participation> Participations { get; set; } = new List<Participation>();
    public virtual ICollection<EmpruntMateriel> EmpruntsMateriel { get; set; } = new List<EmpruntMateriel>();
    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    
    public string NomComplet => $"{Prenom} {Nom}";
}

