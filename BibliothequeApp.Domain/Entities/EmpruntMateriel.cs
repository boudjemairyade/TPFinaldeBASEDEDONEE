namespace BibliothequeApp.Domain.Entities;

public class EmpruntMateriel
{
    public int Id { get; set; }
    public int UsagerId { get; set; }
    public int MaterielId { get; set; }
    public DateTime DateEmprunt { get; set; } = DateTime.Now;
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourEffective { get; set; }
    public string? Notes { get; set; }
    
    public virtual Usager Usager { get; set; } = null!;
    public virtual Materiel Materiel { get; set; } = null!;
}

