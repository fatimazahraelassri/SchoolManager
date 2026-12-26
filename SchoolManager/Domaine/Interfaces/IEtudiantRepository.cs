namespace SchoolManager.Domaine;

public interface IEtudiantRepository
{
    Task<Etudiant?> GetByIdAsync(int id);
    Task<List<Etudiant>> RechercherAsync(string critere);
    Task<List<Etudiant>> ListerParClasseAsync(int classeId, int anneeId);
    Task AjouterAsync(Etudiant e);
    Task ModifierAsync(Etudiant e);
    Task SupprimerAsync(int id);
}