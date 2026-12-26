namespace SchoolManager.Domaine;

/// <summary>Informations communes à Etudiant et Enseignant.</summary>
public abstract class Personne
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public DateTime DateNaissance { get; set; }
    public string Telephone { get; set; } = "";
    public string Email { get; set; } = "";

    public string NomComplet => $"{Nom} {Prenom}";
}
