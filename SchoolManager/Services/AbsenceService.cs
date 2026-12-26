namespace SchoolManager.Services;

public class AbsenceService(
    IAbsenceRepository absences,
    IEnseignementRepository enseignements,
    IInscriptionRepository inscriptions,
    IAuthService auth) : IAbsenceService
{
    public Task<List<Absence>> ListerParEtudiantAsync(int etudiantId) => absences.ListerParEtudiantAsync(etudiantId);

    public async Task SaisirAsync(Absence a)
    {
        VerifierSaisie(a);
        var enseignement = await VerifierDroitAsync(a.EnseignementId);
        if (!await inscriptions.EstInscritAsync(a.EtudiantId, enseignement.ClasseId, enseignement.AnneeId))
            throw new MetierException("Cet étudiant n'est pas inscrit dans cette classe.");
        await absences.AjouterAsync(a);
    }

    public async Task ModifierAsync(Absence a)
    {
        VerifierSaisie(a);
        await VerifierAbsenceAsync(a.Id);
        await absences.ModifierAsync(a);
    }

    public Task JustifierAsync(int id, string motif)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire);
        if (string.IsNullOrWhiteSpace(motif)) throw new MetierException("Le motif est obligatoire pour justifier.");
        return absences.JustifierAsync(id, motif.Trim());
    }

    public async Task SupprimerAsync(int id)
    {
        await VerifierAbsenceAsync(id);
        await absences.SupprimerAsync(id);
    }

    private static void VerifierSaisie(Absence a)
    {
        if (a.Date.Date > DateTime.Today) throw new MetierException("La date ne peut pas être dans le futur.");
        if (a.DureeMinutes is <= 0 or > 600)
            throw new MetierException("La durée doit être comprise entre 1 et 600 minutes.");
    }

    private async Task VerifierAbsenceAsync(int absenceId)
    {
        // On relit l'absence en base : c'est son vrai enseignement qui décide du droit.
        var absence = await absences.GetByIdAsync(absenceId) ?? throw new MetierException("Absence introuvable.");
        await VerifierDroitAsync(absence.EnseignementId);
    }

    private async Task<Enseignement> VerifierDroitAsync(int enseignementId)
    {
        var enseignement = await enseignements.GetByIdAsync(enseignementId)
                           ?? throw new MetierException("Enseignement introuvable.");
        auth.VerifierAcces(enseignement);
        return enseignement;
    }
}
