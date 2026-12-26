using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class CreneauRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), ICreneauRepository
{
    private const string Selection = """
        SELECT cr.*, c.nom AS classe, m.nom AS matiere, CONCAT(p.nom, ' ', p.prenom) AS enseignant
        FROM creneau cr
        JOIN enseignement en ON en.id_enseignement = cr.id_enseignement
        JOIN classe c ON c.id_classe = en.id_classe
        JOIN matiere m ON m.id_matiere = en.id_matiere
        JOIN enseignant p ON p.id_enseignant = en.id_enseignant
        WHERE en.id_annee = @annee
        """;
    private const string Ordre = " ORDER BY cr.jour, cr.heure_debut, c.nom";

    public Task<List<Creneau>> ListerParAnneeAsync(int anneeId) =>
        LireAsync(Selection + Ordre, Convertir, ("@annee", anneeId));

    public Task<List<Creneau>> ListerParEnseignantAsync(int enseignantId, int anneeId) =>
        LireAsync(Selection + " AND en.id_enseignant = @enseignant" + Ordre, Convertir,
            ("@annee", anneeId), ("@enseignant", enseignantId));

    public async Task<bool> ConflitExisteAsync(Creneau c) =>
        await CompterAsync("""
            SELECT COUNT(*)
            FROM creneau cr
            JOIN enseignement en ON en.id_enseignement = cr.id_enseignement
            JOIN enseignement nouveau ON nouveau.id_enseignement = @enseignement
                                     AND nouveau.id_annee = en.id_annee
            WHERE cr.jour = @jour AND cr.heure_debut < @fin AND cr.heure_fin > @debut
              AND (en.id_classe = nouveau.id_classe
                   OR en.id_enseignant = nouveau.id_enseignant
                   OR (cr.salle <> '' AND cr.salle = @salle))
            """,
            ("@enseignement", c.EnseignementId), ("@jour", c.Jour),
            ("@debut", c.HeureDebut), ("@fin", c.HeureFin), ("@salle", c.Salle)) > 0;

    public async Task AjouterAsync(Creneau c) =>
        c.Id = await InsererAsync("""
            INSERT INTO creneau (jour, heure_debut, heure_fin, salle, id_enseignement)
            VALUES (@jour, @debut, @fin, @salle, @enseignement)
            """,
            ("@jour", c.Jour), ("@debut", c.HeureDebut), ("@fin", c.HeureFin),
            ("@salle", c.Salle), ("@enseignement", c.EnseignementId));

    public Task SupprimerAsync(int id) =>
        ExecuterAsync("DELETE FROM creneau WHERE id_creneau = @id", ("@id", id));

    private static Creneau Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_creneau"),
        Jour = r.GetInt32("jour"),
        HeureDebut = r.GetFieldValue<TimeSpan>("heure_debut"),
        HeureFin = r.GetFieldValue<TimeSpan>("heure_fin"),
        Salle = r.GetString("salle"),
        EnseignementId = r.GetInt32("id_enseignement"),
        NomClasse = r.GetString("classe"),
        NomMatiere = r.GetString("matiere"),
        NomEnseignant = r.GetString("enseignant")
    };
}
