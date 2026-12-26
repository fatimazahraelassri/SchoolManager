using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class StatistiqueRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IStatistiqueRepository
{
    private const string Totaux =
        "COUNT(*) AS total, SUM(ab.justifiee = 1) AS justifiees, SUM(ab.duree_minutes) AS minutes";

    public Task<List<StatistiqueAbsence>> AbsencesParClasseAsync(int anneeId) =>
        LireAsync($"""
            SELECT c.nom AS libelle, {Totaux}
            FROM absence ab
            JOIN enseignement en ON en.id_enseignement = ab.id_enseignement
            JOIN classe c ON c.id_classe = en.id_classe
            WHERE en.id_annee = @annee
            GROUP BY c.id_classe, c.nom
            ORDER BY total DESC, c.nom
            """, Convertir, ("@annee", anneeId));

    public Task<List<StatistiqueAbsence>> AbsencesParEtudiantAsync(int anneeId) =>
        LireAsync($"""
            SELECT CONCAT(e.nom, ' ', e.prenom) AS libelle, {Totaux}
            FROM absence ab
            JOIN enseignement en ON en.id_enseignement = ab.id_enseignement
            JOIN etudiant e ON e.id_etudiant = ab.id_etudiant
            WHERE en.id_annee = @annee
            GROUP BY e.id_etudiant, e.nom, e.prenom
            ORDER BY total DESC, e.nom
            """, Convertir, ("@annee", anneeId));

    private static StatistiqueAbsence Convertir(DbDataReader r) => new()
    {
        Libelle = r.GetString("libelle"),
        Total = Convert.ToInt32(r["total"]),
        Justifiees = Convert.ToInt32(r["justifiees"]),
        Minutes = Convert.ToInt32(r["minutes"])
    };
}
