namespace SchoolManager.Services;

public class StatistiqueService(IStatistiqueRepository statistiques, IAuthService auth) : IStatistiqueService
{
    public Task<List<StatistiqueAbsence>> AbsencesParClasseAsync(int anneeId)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire);
        return statistiques.AbsencesParClasseAsync(anneeId);
    }

    public Task<List<StatistiqueAbsence>> AbsencesParEtudiantAsync(int anneeId)
    {
        auth.ExigerRole(Role.Administrateur, Role.Secretaire);
        return statistiques.AbsencesParEtudiantAsync(anneeId);
    }
}
