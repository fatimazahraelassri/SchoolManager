namespace SchoolManager.Domaine;

public interface IEvaluationRepository
{
    Task<Evaluation?> GetByIdAsync(int id);
    Task<List<Evaluation>> ListerParEnseignementAsync(int enseignementId);
    Task AjouterAsync(Evaluation ev);

    /// <summary>Tous les étudiants de la classe, avec leur note si elle existe.</summary>
    Task<List<Note>> ListerNotesAsync(int evaluationId);
    Task EnregistrerNoteAsync(Note note);
    Task SupprimerNoteAsync(int evaluationId, int etudiantId);
    Task<List<Note>> GetNotesEtudiantAsync(int etudiantId, int anneeId);
}