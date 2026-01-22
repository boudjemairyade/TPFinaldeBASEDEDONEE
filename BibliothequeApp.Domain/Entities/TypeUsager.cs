namespace BibliothequeApp.Domain.Entities;

public class TypeUsager
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public virtual ICollection<Usager> Usagers { get; set; } = new List<Usager>();
}

