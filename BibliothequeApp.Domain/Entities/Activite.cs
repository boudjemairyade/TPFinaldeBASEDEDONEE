namespace BibliothequeApp.Domain.Entities;

public class Activite
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DateActivite { get; set; }
    public int CapaciteMax { get; set; }
    public int EmployeId { get; set; }
    
    public virtual Employe Employe { get; set; } = null!;
    public virtual ICollection<Participation> Participations { get; set; } = new List<Participation>();
}

