namespace SchoolManager.Services;

public interface IEnseignantService
{
    Task<List<Enseignant>> ListerAsync();
    Task EnregistrerAsync(Enseignant e);
    Task SupprimerAsync(int id);
}
