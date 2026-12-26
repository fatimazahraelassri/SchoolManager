namespace SchoolManager.Domaine;

public class Etudiant : Personne
{
    public string Matricule { get; set; } = "";
    public string Adresse { get; set; } = "";

    /// <summary>Classe de l'année active (vide si l'étudiant n'est pas inscrit).</summary>
    public string ClasseActuelle { get; set; } = "";

    public Etudiant Copier() => (Etudiant)MemberwiseClone();
}