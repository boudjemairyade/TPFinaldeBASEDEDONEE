namespace BibliothequeApp.Domain.Entities;

public class Evaluation
{
    public int Id { get; set; }
    public int UsagerId { get; set; }
    public int LivreId { get; set; }
    public int Note { get; set; }
    public string? Commentaire { get; set; }
    public DateTime DateEvaluation { get; set; } = DateTime.Now;
    
    public virtual Usager Usager { get; set; } = null!;
    public virtual Livre Livre { get; set; } = null!;
}

