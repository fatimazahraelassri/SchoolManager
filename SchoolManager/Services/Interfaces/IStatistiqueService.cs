namespace SchoolManager.Services;

public interface IStatistiqueService
{
    Task<List<StatistiqueAbsence>> AbsencesParClasseAsync(int anneeId);
    Task<List<StatistiqueAbsence>> AbsencesParEtudiantAsync(int anneeId);
}