namespace BibliothequeApp.Domain.Entities;

public class Emprunt
{
    public int Id { get; set; }
    public int UsagerId { get; set; }
    public int LivreId { get; set; }
    public DateTime DateEmprunt { get; set; } = DateTime.Now;
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourEffective { get; set; }
    public decimal? Penalite { get; set; }
    
    public virtual Usager Usager { get; set; } = null!;
    public virtual Livre Livre { get; set; } = null!;
    
    public string Etat
    {
        get
        {
            if (DateRetourEffective.HasValue)
                return "Retourné";
            if (DateTime.Now > DateRetourPrevue)
                return "En retard";
            return "En cours";
        }
    }
}

