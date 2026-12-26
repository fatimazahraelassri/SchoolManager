namespace SchoolManager.Domaine;

public interface IStatistiqueRepository
{
    Task<List<StatistiqueAbsence>> AbsencesParClasseAsync(int anneeId);
    Task<List<StatistiqueAbsence>> AbsencesParEtudiantAsync(int anneeId);
}