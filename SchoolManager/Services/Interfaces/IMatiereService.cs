namespace SchoolManager.Services;

public interface IMatiereService
{
    Task<List<Matiere>> ListerAsync();
    Task EnregistrerAsync(Matiere m);
    Task SupprimerAsync(int id);
}
