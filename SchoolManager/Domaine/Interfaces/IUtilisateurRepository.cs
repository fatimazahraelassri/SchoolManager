namespace SchoolManager.Domaine;

public interface IUtilisateurRepository
{
    Task<List<Utilisateur>> ListerAsync();
    Task<Utilisateur?> GetParLoginAsync(string login);
    Task AjouterAsync(Utilisateur u);
    Task DesactiverAsync(int id);

    /// <summary>Enregistre une demande si le compte existe et est actif.</summary>
    Task DemanderMotDePasseAsync(string login);

    /// <summary>Identifiants des comptes qui attendent un nouveau mot de passe.</summary>
    Task<List<int>> ListerDemandesAsync();

    /// <summary>Change le mot de passe et supprime la demande.</summary>
    Task ChangerMotDePasseAsync(int id, string hash);
}
