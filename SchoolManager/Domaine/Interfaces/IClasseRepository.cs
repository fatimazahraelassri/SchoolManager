namespace SchoolManager.Domaine;

public interface IClasseRepository
{
    Task<List<Classe>> ListerAsync();
    Task AjouterAsync(Classe c);
    Task ModifierAsync(Classe c);
    Task SupprimerAsync(int id);
    Task<int> GetEffectifAsync(int classeId, int anneeId);
}
