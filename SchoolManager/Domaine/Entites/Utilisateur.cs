namespace SchoolManager.Domaine;

public class Utilisateur
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string MotDePasseHash { get; set; } = "";
    public Role Role { get; set; }
    public bool Actif { get; set; } = true;

    /// <summary>Renseigné seulement pour le compte d'un enseignant.</summary>
    public int? EnseignantId { get; set; }
}
