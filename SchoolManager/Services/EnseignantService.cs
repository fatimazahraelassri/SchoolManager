namespace SchoolManager.Services;

public class EnseignantService(IEnseignantRepository enseignants, IAuthService auth) : IEnseignantService
{
    public Task<List<Enseignant>> ListerAsync() => enseignants.ListerAsync();

    public Task EnregistrerAsync(Enseignant e)
    {
        auth.ExigerRole(Role.Administrateur);
        if (string.IsNullOrWhiteSpace(e.Nom)) throw new MetierException("Le nom est obligatoire.");
        if (string.IsNullOrWhiteSpace(e.Prenom)) throw new MetierException("Le prénom est obligatoire.");
        if (e.DateNaissance.Date >= e.DateEmbauche.Date)
            throw new MetierException("La date d'embauche doit suivre la date de naissance.");

        return e.Id == 0 ? enseignants.AjouterAsync(e) : enseignants.ModifierAsync(e);
    }

    public Task SupprimerAsync(int id)
    {
        auth.ExigerRole(Role.Administrateur);
        return enseignants.SupprimerAsync(id);
    }
}
