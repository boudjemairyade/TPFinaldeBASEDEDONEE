namespace BibliothequeApp.Domain.Entities;

public class Materiel
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? NumeroSerie { get; set; }
    public bool EstDisponible { get; set; } = true;
    public string? Etat { get; set; }
    
    public virtual ICollection<EmpruntMateriel> EmpruntsMateriel { get; set; } = new List<EmpruntMateriel>();
}

