namespace SchoolManager.Services;

public class EmploiDuTempsService(ICreneauRepository creneaux, IAuthService auth) : IEmploiDuTempsService
{
    public bool PeutModifier => auth.UtilisateurConnecte?.Role is Role.Administrateur or Role.Secretaire;

    public Task<List<Creneau>> ListerAsync(int anneeId)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire, Role.Enseignant);
        return PeutModifier
            ? creneaux.ListerParAnneeAsync(anneeId)
            : creneaux.ListerParEnseignantAsync(auth.UtilisateurConnecte!.EnseignantId ?? 0, anneeId);
    }

    public async Task AjouterAsync(Creneau c)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire);
        c.Salle = c.Salle.Trim();
        if (c.HeureFin <= c.HeureDebut) throw new MetierException("L'heure de fin doit suivre l'heure de début.");
        if (await creneaux.ConflitExisteAsync(c))
            throw new MetierException("Conflit : la classe, l'enseignant ou la salle est déjà occupé à cette heure.");
        await creneaux.AjouterAsync(c);
    }

    public Task SupprimerAsync(int id)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire);
        return creneaux.SupprimerAsync(id);
    }
}
