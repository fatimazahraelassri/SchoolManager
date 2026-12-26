namespace SchoolManager.Domaine;

public interface IMatiereRepository
{
    Task<List<Matiere>> ListerAsync();
    Task AjouterAsync(Matiere m);
    Task ModifierAsync(Matiere m);
    Task SupprimerAsync(int id);
}
