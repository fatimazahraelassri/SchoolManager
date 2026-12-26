namespace SchoolManager.Domaine;

public interface ICreneauRepository
{
    Task<List<Creneau>> ListerParAnneeAsync(int anneeId);
    Task<List<Creneau>> ListerParEnseignantAsync(int enseignantId, int anneeId);

    /// <summary>Vrai si la classe, l'enseignant ou la salle est déjà pris à cette heure.</summary>
    Task<bool> ConflitExisteAsync(Creneau c);
    Task AjouterAsync(Creneau c);
    Task SupprimerAsync(int id);
}
