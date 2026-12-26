namespace SchoolManager.Domaine;

public interface IAbsenceRepository
{
    Task<Absence?> GetByIdAsync(int id);
    Task<List<Absence>> ListerParEtudiantAsync(int etudiantId);
    Task AjouterAsync(Absence a);
    Task ModifierAsync(Absence a);
    Task JustifierAsync(int id, string motif);
    Task SupprimerAsync(int id);
}
