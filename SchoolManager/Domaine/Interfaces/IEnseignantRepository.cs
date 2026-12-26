namespace SchoolManager.Domaine;

public interface IEnseignantRepository
{
    Task<List<Enseignant>> ListerAsync();
    Task AjouterAsync(Enseignant e);
    Task ModifierAsync(Enseignant e);
    Task SupprimerAsync(int id);
}
