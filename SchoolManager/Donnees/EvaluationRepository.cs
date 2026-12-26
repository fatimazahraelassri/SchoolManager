using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class EvaluationRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IEvaluationRepository
{
    public async Task<Evaluation?> GetByIdAsync(int id) =>
        (await LireAsync("SELECT * FROM evaluation WHERE id_evaluation = @id",
            ConvertirEvaluation, ("@id", id))).FirstOrDefault();

    public Task<List<Evaluation>> ListerParEnseignementAsync(int enseignementId) =>
        LireAsync("""
            SELECT * FROM evaluation WHERE id_enseignement = @enseignement
            ORDER BY periode, date_evaluation
            """, ConvertirEvaluation, ("@enseignement", enseignementId));

    public async Task AjouterAsync(Evaluation ev) =>
        ev.Id = await InsererAsync("""
            INSERT INTO evaluation (titre, periode, date_evaluation, id_enseignement)
            VALUES (@titre, @periode, @date, @enseignement)
            """,
            ("@titre", ev.Titre), ("@periode", ev.Periode),
            ("@date", ev.Date.Date), ("@enseignement", ev.EnseignementId));

    public Task<List<Note>> ListerNotesAsync(int evaluationId) =>
        LireAsync("""
            SELECT COALESCE(n.id_note, 0) AS id_note, n.valeur, ev.id_evaluation, e.id_etudiant,
                   CONCAT(e.nom, ' ', e.prenom) AS etudiant, m.id_matiere, m.coefficient
            FROM evaluation ev
            JOIN enseignement en ON en.id_enseignement = ev.id_enseignement
            JOIN matiere m ON m.id_matiere = en.id_matiere
            JOIN inscription i ON i.id_classe = en.id_classe AND i.id_annee = en.id_annee
            JOIN etudiant e ON e.id_etudiant = i.id_etudiant
            LEFT JOIN note n ON n.id_evaluation = ev.id_evaluation AND n.id_etudiant = e.id_etudiant
            WHERE ev.id_evaluation = @evaluation
            ORDER BY e.nom, e.prenom
            """, ConvertirNote, ("@evaluation", evaluationId));

    /// <summary>Ajoute la note, ou la remplace si l'étudiant en a déjà une pour cette évaluation.</summary>
    public Task EnregistrerNoteAsync(Note note) =>
        ExecuterAsync("""
            INSERT INTO note (valeur, id_evaluation, id_etudiant)
            VALUES (@valeur, @evaluation, @etudiant)
            ON DUPLICATE KEY UPDATE valeur = @valeur
            """,
            ("@valeur", note.Valeur!.Value), ("@evaluation", note.EvaluationId), ("@etudiant", note.EtudiantId));

    public Task SupprimerNoteAsync(int evaluationId, int etudiantId) =>
        ExecuterAsync("DELETE FROM note WHERE id_evaluation = @evaluation AND id_etudiant = @etudiant",
            ("@evaluation", evaluationId), ("@etudiant", etudiantId));

    public Task<List<Note>> GetNotesEtudiantAsync(int etudiantId, int anneeId) =>
        LireAsync("""
            SELECT n.id_note, n.valeur, n.id_evaluation, n.id_etudiant,
                   CONCAT(e.nom, ' ', e.prenom) AS etudiant, m.id_matiere, m.coefficient
            FROM note n
            JOIN etudiant e ON e.id_etudiant = n.id_etudiant
            JOIN evaluation ev ON ev.id_evaluation = n.id_evaluation
            JOIN enseignement en ON en.id_enseignement = ev.id_enseignement
            JOIN matiere m ON m.id_matiere = en.id_matiere
            WHERE n.id_etudiant = @etudiant AND en.id_annee = @annee
            """, ConvertirNote, ("@etudiant", etudiantId), ("@annee", anneeId));

    private static Evaluation ConvertirEvaluation(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_evaluation"),
        Titre = r.GetString("titre"),
        Periode = r.GetInt32("periode"),
        Date = r.GetDateTime("date_evaluation"),
        EnseignementId = r.GetInt32("id_enseignement")
    };

    private static Note ConvertirNote(DbDataReader r) => new()
    {
        Id = Convert.ToInt32(r["id_note"]),
        Valeur = r.IsDBNull("valeur") ? null : r.GetDecimal("valeur"),
        EvaluationId = r.GetInt32("id_evaluation"),
        EtudiantId = r.GetInt32("id_etudiant"),
        NomEtudiant = r.GetString("etudiant"),
        MatiereId = r.GetInt32("id_matiere"),
        Coefficient = r.GetDecimal("coefficient")
    };
}
