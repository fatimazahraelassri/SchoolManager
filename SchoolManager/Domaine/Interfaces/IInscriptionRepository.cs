namespace SchoolManager.Domaine;

public interface IInscriptionRepository
{
    Task AjouterAsync(Inscription i);
    Task<bool> ExisteAsync(int etudiantId, int anneeId);
    Task<bool> EstInscritAsync(int etudiantId, int classeId, int anneeId);
}