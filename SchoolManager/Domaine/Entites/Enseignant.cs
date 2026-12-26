namespace SchoolManager.Domaine;

public class Enseignant : Personne
{
    public string Specialite { get; set; } = "";
    public DateTime DateEmbauche { get; set; } = DateTime.Today;

    public Enseignant Copier() => (Enseignant)MemberwiseClone();
}
