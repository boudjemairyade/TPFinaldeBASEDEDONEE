namespace BibliothequeApp.Domain.Entities;

public class Participation
{
    public int Id { get; set; }
    public int UsagerId { get; set; }
    public int ActiviteId { get; set; }
    public DateTime DateInscription { get; set; } = DateTime.Now;
    public bool EstPresent { get; set; }
    
    public virtual Usager Usager { get; set; } = null!;
    public virtual Activite Activite { get; set; } = null!;
}

