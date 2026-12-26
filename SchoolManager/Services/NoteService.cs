namespace SchoolManager.Services;

public class NoteService(
    IEvaluationRepository evaluations,
    IEnseignementRepository enseignements,
    IInscriptionRepository inscriptions,
    IAuthService auth) : INoteService
{
    public Task<List<Evaluation>> ListerEvaluationsAsync(int enseignementId) =>
        evaluations.ListerParEnseignementAsync(enseignementId);

    public Task<List<Note>> ListerNotesAsync(int evaluationId) => evaluations.ListerNotesAsync(evaluationId);

    public async Task CreerEvaluationAsync(Evaluation ev)
    {
        if (string.IsNullOrWhiteSpace(ev.Titre)) throw new MetierException("Le titre est obligatoire.");
        if (ev.Periode is < 1 or > 3) throw new MetierException("La période doit être 1, 2 ou 3.");
        await VerifierEnseignementAsync(ev.EnseignementId);
        await evaluations.AjouterAsync(ev);
    }

    public async Task SaisirNoteAsync(int evaluationId, int etudiantId, decimal valeur)
    {
        if (valeur is < 0 or > 20) throw new MetierException("La note doit être comprise entre 0 et 20.");

        var enseignement = await VerifierEvaluationAsync(evaluationId);
        if (!await inscriptions.EstInscritAsync(etudiantId, enseignement.ClasseId, enseignement.AnneeId))
            throw new MetierException("Cet étudiant n'est pas inscrit dans la classe évaluée.");

        await evaluations.EnregistrerNoteAsync(new Note
        {
            EvaluationId = evaluationId, EtudiantId = etudiantId, Valeur = valeur
        });
    }

    public async Task SupprimerNoteAsync(int evaluationId, int etudiantId)
    {
        await VerifierEvaluationAsync(evaluationId);
        await evaluations.SupprimerNoteAsync(evaluationId, etudiantId);
    }

    /// <summary>
    /// 1. moyenne des notes dans chaque matière ;
    /// 2. moyenne de ces résultats, pondérée par le coefficient de la matière.
    /// Renvoie null si l'étudiant n'a aucune note.
    /// </summary>
    public async Task<decimal?> CalculerMoyenneAsync(int etudiantId, int anneeId)
    {
        var notes = await evaluations.GetNotesEtudiantAsync(etudiantId, anneeId);
        if (notes.Count == 0) return null;

        var matieres = notes
            .GroupBy(n => n.MatiereId)
            .Select(g => (Moyenne: g.Average(n => n.Valeur!.Value), g.First().Coefficient))
            .ToList();

        return Math.Round(matieres.Sum(m => m.Moyenne * m.Coefficient) / matieres.Sum(m => m.Coefficient), 2);
    }

    private async Task<Enseignement> VerifierEvaluationAsync(int evaluationId)
    {
        var evaluation = await evaluations.GetByIdAsync(evaluationId)
                         ?? throw new MetierException("Évaluation introuvable.");
        return await VerifierEnseignementAsync(evaluation.EnseignementId);
    }

    private async Task<Enseignement> VerifierEnseignementAsync(int enseignementId)
    {
        auth.ExigerRole(Role.Administrateur, Role.Enseignant);
        var enseignement = await enseignements.GetByIdAsync(enseignementId)
                           ?? throw new MetierException("Enseignement introuvable.");
        auth.VerifierAcces(enseignement);
        return enseignement;
    }
}
