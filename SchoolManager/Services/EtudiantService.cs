namespace SchoolManager.Services;

public class EtudiantService(
    IEtudiantRepository etudiants,
    IInscriptionRepository inscriptions,
    IClasseRepository classes,
    IAuthService auth) : IEtudiantService
{
    public Task<List<Etudiant>> RechercherAsync(string critere) => etudiants.RechercherAsync(critere.Trim());

    public Task<List<Etudiant>> ListerParClasseAsync(int classeId, int anneeId) =>
        etudiants.ListerParClasseAsync(classeId, anneeId);

    public Task EnregistrerAsync(Etudiant e)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire);
        if (string.IsNullOrWhiteSpace(e.Matricule)) throw new MetierException("Le matricule est obligatoire.");
        if (string.IsNullOrWhiteSpace(e.Nom)) throw new MetierException("Le nom est obligatoire.");
        if (string.IsNullOrWhiteSpace(e.Prenom)) throw new MetierException("Le prénom est obligatoire.");
        if (e.DateNaissance.Date >= DateTime.Today) throw new MetierException("La date de naissance est invalide.");

        return e.Id == 0 ? etudiants.AjouterAsync(e) : etudiants.ModifierAsync(e);
    }

    public async Task InscrireAsync(int etudiantId, int classeId, int anneeId)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire);
        if (await inscriptions.ExisteAsync(etudiantId, anneeId))
            throw new MetierException("Cet étudiant est déjà inscrit pour cette année.");

        var classe = (await classes.ListerAsync()).FirstOrDefault(c => c.Id == classeId)
                     ?? throw new MetierException("Classe introuvable.");
        if (await classes.GetEffectifAsync(classeId, anneeId) >= classe.Capacite)
            throw new MetierException($"La classe {classe.Nom} est complète ({classe.Capacite} places).");

        await inscriptions.AjouterAsync(new Inscription
        {
            EtudiantId = etudiantId, ClasseId = classeId, AnneeId = anneeId
        });
    }

    public Task SupprimerAsync(int id)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire);
        return etudiants.SupprimerAsync(id);
    }
}
