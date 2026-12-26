using System.Text.RegularExpressions;

namespace SchoolManager.Services;

public class ClasseService(
    IClasseRepository classes,
    IAnneeScolaireRepository annees,
    IEnseignementRepository enseignements,
    IAuthService auth) : IClasseService
{
    public Task<List<Classe>> ListerAsync() => classes.ListerAsync();

    public Task EnregistrerAsync(Classe c)
    {
        auth.ExigerRole(Role.Administrateur);
        if (string.IsNullOrWhiteSpace(c.Nom)) throw new MetierException("Le nom de la classe est obligatoire.");
        if (string.IsNullOrWhiteSpace(c.Niveau)) throw new MetierException("Le niveau est obligatoire.");
        if (c.Capacite <= 0) throw new MetierException("La capacité doit être positive.");

        return c.Id == 0 ? classes.AjouterAsync(c) : classes.ModifierAsync(c);
    }

    public Task SupprimerAsync(int id)
    {
        auth.ExigerRole(Role.Administrateur);
        return classes.SupprimerAsync(id);
    }

    public Task<List<AnneeScolaire>> ListerAnneesAsync() => annees.ListerAsync();

    public async Task<AnneeScolaire> GetAnneeActiveAsync() =>
        (await annees.ListerAsync()).FirstOrDefault(a => a.EstActive)
        ?? throw new MetierException("Aucune année scolaire active : activez-en une dans l'écran Classes.");

    public Task CreerAnneeAsync(AnneeScolaire annee)
    {
        auth.ExigerRole(Role.Administrateur);
        annee.Libelle = annee.Libelle.Trim();
        var format = Regex.Match(annee.Libelle, @"^(\d{4})-(\d{4})$");
        if (!format.Success || int.Parse(format.Groups[2].Value) != int.Parse(format.Groups[1].Value) + 1)
            throw new MetierException("Le libellé doit avoir la forme 2026-2027.");
        return annees.AjouterAsync(annee);
    }

    public Task ActiverAnneeAsync(int anneeId)
    {
        auth.ExigerRole(Role.Administrateur);
        return annees.ActiverAsync(anneeId);
    }

    public Task<List<Enseignement>> ListerEnseignementsAsync(int classeId, int anneeId) =>
        enseignements.GetParClasseAsync(classeId, anneeId);

    public async Task<List<Enseignement>> ListerEnseignementsAccessiblesAsync(int anneeId)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire, Role.Enseignant);
        var utilisateur = auth.UtilisateurConnecte!;
        var liste = await enseignements.ListerParAnneeAsync(anneeId);
        return utilisateur.Role == Role.Enseignant
            ? liste.Where(e => e.EnseignantId == utilisateur.EnseignantId).ToList()
            : liste;
    }

    public async Task AffecterEnseignantAsync(int enseignantId, int matiereId, int classeId, int anneeId,
        int volumeHoraire)
    {
        auth.ExigerRole(Role.Administrateur);
        if (volumeHoraire <= 0) throw new MetierException("Le volume horaire doit être positif.");
        if ((await enseignements.GetParClasseAsync(classeId, anneeId)).Any(e => e.MatiereId == matiereId))
            throw new MetierException("Cette matière a déjà un enseignant dans cette classe.");

        await enseignements.AjouterAsync(new Enseignement
        {
            EnseignantId = enseignantId, MatiereId = matiereId,
            ClasseId = classeId, AnneeId = anneeId, VolumeHoraire = volumeHoraire
        });
    }

    public Task RetirerEnseignementAsync(int enseignementId)
    {
        auth.ExigerRole(Role.Administrateur);
        return enseignements.SupprimerAsync(enseignementId);
    }
}
