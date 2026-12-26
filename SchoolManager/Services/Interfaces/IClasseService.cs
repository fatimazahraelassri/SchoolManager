namespace SchoolManager.Services;

public interface IClasseService
{
    Task<List<Classe>> ListerAsync();
    Task EnregistrerAsync(Classe c);
    Task SupprimerAsync(int id);

    Task<List<AnneeScolaire>> ListerAnneesAsync();
    Task<AnneeScolaire> GetAnneeActiveAsync();
    Task CreerAnneeAsync(AnneeScolaire annee);
    Task ActiverAnneeAsync(int anneeId);

    Task<List<Enseignement>> ListerEnseignementsAsync(int classeId, int anneeId);

    /// <summary>Tous les enseignements de l'année, ou seulement les siens pour un enseignant.</summary>
    Task<List<Enseignement>> ListerEnseignementsAccessiblesAsync(int anneeId);
    Task AffecterEnseignantAsync(int enseignantId, int matiereId, int classeId, int anneeId, int volumeHoraire);
    Task RetirerEnseignementAsync(int enseignementId);
}
