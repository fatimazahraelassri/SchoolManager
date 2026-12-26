namespace SchoolManager.Domaine;

public class Matiere
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Nom { get; set; } = "";
    public decimal Coefficient { get; set; } = 1;

    public Matiere Copier() => (Matiere)MemberwiseClone();
}
