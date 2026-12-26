namespace SchoolManager.Services;

public class MatiereService(IMatiereRepository matieres, IAuthService auth) : IMatiereService
{
    public Task<List<Matiere>> ListerAsync() => matieres.ListerAsync();

    public Task EnregistrerAsync(Matiere m)
    {
        auth.ExigerRole(Role.Administrateur);
        if (string.IsNullOrWhiteSpace(m.Code)) throw new MetierException("Le code est obligatoire.");
        if (string.IsNullOrWhiteSpace(m.Nom)) throw new MetierException("Le nom est obligatoire.");
        if (m.Coefficient is <= 0 or > 20) throw new MetierException("Le coefficient doit être compris entre 0 et 20.");

        return m.Id == 0 ? matieres.AjouterAsync(m) : matieres.ModifierAsync(m);
    }

    public Task SupprimerAsync(int id)
    {
        auth.ExigerRole(Role.Administrateur);
        return matieres.SupprimerAsync(id);
    }
}
