namespace SchoolManager.Domaine;

public interface IEnseignementRepository
{
    Task<Enseignement?> GetByIdAsync(int id);
    Task<List<Enseignement>> GetParClasseAsync(int classeId, int anneeId);
    Task<List<Enseignement>> ListerParAnneeAsync(int anneeId);
    Task AjouterAsync(Enseignement e);
    Task SupprimerAsync(int id);
}
