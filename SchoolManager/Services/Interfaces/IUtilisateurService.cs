namespace SchoolManager.Services;

public interface IUtilisateurService
{
    Task<List<Utilisateur>> ListerAsync();
    Task CreerAsync(Utilisateur u, string motDePasse);
    Task DesactiverAsync(int id);
}
