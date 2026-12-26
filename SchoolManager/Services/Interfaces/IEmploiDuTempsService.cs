namespace SchoolManager.Services;

public interface IEmploiDuTempsService
{
    /// <summary>Faux pour un enseignant : il ne fait que consulter son emploi du temps.</summary>
    bool PeutModifier { get; }
    Task<List<Creneau>> ListerAsync(int anneeId);
    Task AjouterAsync(Creneau c);
    Task SupprimerAsync(int id);
}
