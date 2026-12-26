namespace SchoolManager.Domaine;

public interface IAnneeScolaireRepository
{
    Task<List<AnneeScolaire>> ListerAsync();
    Task AjouterAsync(AnneeScolaire a);
    Task ActiverAsync(int id);
}
