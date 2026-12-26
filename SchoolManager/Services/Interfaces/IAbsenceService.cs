namespace SchoolManager.Services;

public interface IAbsenceService
{
    Task<List<Absence>> ListerParEtudiantAsync(int etudiantId);
    Task SaisirAsync(Absence a);
    Task ModifierAsync(Absence a);
    Task JustifierAsync(int id, string motif);
    Task SupprimerAsync(int id);
}
