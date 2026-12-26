namespace SchoolManager.Services;

public class UtilisateurService(
    IUtilisateurRepository utilisateurs,
    IPasswordHasher hasher,
    IAuthService auth) : IUtilisateurService
{
    public Task<List<Utilisateur>> ListerAsync()
    {
        auth.ExigerRole(Role.Administrateur);
        return utilisateurs.ListerAsync();
    }

    public Task CreerAsync(Utilisateur u, string motDePasse)
    {
        auth.ExigerRole(Role.Administrateur);
        u.Login = u.Login.Trim();
        if (u.Login == "") throw new MetierException("Le login est obligatoire.");
        if (motDePasse.Length < 8) throw new MetierException("Le mot de passe doit contenir au moins 8 caractères.");
        if (u.Role == Role.Enseignant && u.EnseignantId is null)
            throw new MetierException("Choisissez l'enseignant lié à ce compte.");
        if (u.Role != Role.Enseignant) u.EnseignantId = null;

        // Le mot de passe en clair n'est jamais enregistré.
        u.MotDePasseHash = hasher.Hacher(motDePasse);
        return utilisateurs.AjouterAsync(u);
    }

    public Task DesactiverAsync(int id)
    {
        auth.ExigerRole(Role.Administrateur);
        if (id == auth.UtilisateurConnecte!.Id)
            throw new MetierException("Vous ne pouvez pas désactiver votre propre compte.");
        return utilisateurs.DesactiverAsync(id);
    }
}
