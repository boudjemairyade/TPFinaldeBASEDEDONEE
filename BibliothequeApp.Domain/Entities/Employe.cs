namespace BibliothequeApp.Domain.Entities;

public class Employe
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public int RoleEmployeId { get; set; }
    
    public virtual RoleEmploye RoleEmploye { get; set; } = null!;
    public virtual ICollection<Activite> Activites { get; set; } = new List<Activite>();
    
    public string NomComplet => $"{Prenom} {Nom}";
}

