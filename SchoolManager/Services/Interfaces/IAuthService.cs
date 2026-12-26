namespace SchoolManager.Services;

public interface IAuthService
{
    Utilisateur? UtilisateurConnecte { get; }
    Task<Utilisateur> ConnecterAsync(string login, string motDePasse);
    void Deconnecter();

    /// <summary>Lève une erreur si l'utilisateur connecté n'a pas l'un des rôles demandés.</summary>
    void ExigerRole(params Role[] roles);

    /// <summary>Un enseignant ne peut agir que sur ses propres enseignements.</summary>
    void VerifierAcces(Enseignement enseignement);
}
