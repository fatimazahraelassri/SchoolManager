namespace SchoolManager.Services;

public interface IEtudiantService
{
    Task<List<Etudiant>> RechercherAsync(string critere);
    Task<List<Etudiant>> ListerParClasseAsync(int classeId, int anneeId);
    Task EnregistrerAsync(Etudiant e);
    Task InscrireAsync(int etudiantId, int classeId, int anneeId);
    Task SupprimerAsync(int id);
}