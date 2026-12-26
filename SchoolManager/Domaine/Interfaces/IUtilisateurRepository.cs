namespace SchoolManager.Domaine;

public interface IUtilisateurRepository
{
    Task<List<Utilisateur>> ListerAsync();
    Task<Utilisateur?> GetParLoginAsync(string login);
    Task AjouterAsync(Utilisateur u);
    Task DesactiverAsync(int id);
}
