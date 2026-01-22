namespace BibliothequeApp.Domain.Entities;

public class RoleEmploye
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public virtual ICollection<Employe> Employes { get; set; } = new List<Employe>();
}

