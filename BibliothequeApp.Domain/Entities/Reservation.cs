namespace BibliothequeApp.Domain.Entities;

public class Reservation
{
    public int Id { get; set; }
    public int UsagerId { get; set; }
    public int LivreId { get; set; }
    public DateTime DateReservation { get; set; } = DateTime.Now;
    public DateTime? DateExpiration { get; set; }
    public bool EstActive { get; set; } = true;
    
    public virtual Usager Usager { get; set; } = null!;
    public virtual Livre Livre { get; set; } = null!;
}

