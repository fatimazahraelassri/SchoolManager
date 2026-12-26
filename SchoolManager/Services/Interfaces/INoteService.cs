namespace SchoolManager.Services;

public interface INoteService
{
    Task<List<Evaluation>> ListerEvaluationsAsync(int enseignementId);
    Task<List<Note>> ListerNotesAsync(int evaluationId);
    Task CreerEvaluationAsync(Evaluation ev);
    Task SaisirNoteAsync(int evaluationId, int etudiantId, decimal valeur);
    Task SupprimerNoteAsync(int evaluationId, int etudiantId);
    Task<decimal?> CalculerMoyenneAsync(int etudiantId, int anneeId);
}