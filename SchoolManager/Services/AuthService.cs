namespace SchoolManager.Services;

public class AuthService(IUtilisateurRepository utilisateurs, IPasswordHasher hasher) : IAuthService
{
    public Utilisateur? UtilisateurConnecte { get; private set; }

    public async Task<Utilisateur> ConnecterAsync(string login, string motDePasse)
    {
        var utilisateur = await utilisateurs.GetParLoginAsync(login.Trim());

        // Même message dans tous les cas : on n'indique pas si le login existe.
        if (utilisateur is null || !utilisateur.Actif || !hasher.Verifier(motDePasse, utilisateur.MotDePasseHash))
            throw new MetierException("Login ou mot de passe incorrect.");

        return UtilisateurConnecte = utilisateur;
    }

    public void Deconnecter() => UtilisateurConnecte = null;

    public Task DemanderMotDePasseAsync(string login)
    {
        login = login.Trim();
        if (login == "") throw new MetierException("Entrez votre login.");
        return utilisateurs.DemanderMotDePasseAsync(login);
    }

    public void ExigerRole(params Role[] roles)
    {
        if (UtilisateurConnecte is null || !roles.Contains(UtilisateurConnecte.Role))
            throw new MetierException("Vous n'avez pas le droit d'effectuer cette action.");
    }

    public void VerifierAcces(Enseignement enseignement)
    {
        if (UtilisateurConnecte is null)
            throw new MetierException("Vous devez être connecté.");
        if (UtilisateurConnecte.Role == Role.Enseignant &&
            UtilisateurConnecte.EnseignantId != enseignement.EnseignantId)
            throw new MetierException("Cet enseignement n'est pas le vôtre.");
    }
}
