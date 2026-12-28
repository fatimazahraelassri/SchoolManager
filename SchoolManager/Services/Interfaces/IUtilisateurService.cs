namespace SchoolManager.Services;

public interface IUtilisateurService
{
    Task<List<Utilisateur>> ListerAsync();
    Task CreerAsync(Utilisateur u, string motDePasse);
    Task DesactiverAsync(int id);
    Task<List<int>> ListerDemandesAsync();
    Task ChangerMotDePasseAsync(int id, string motDePasse);
}
