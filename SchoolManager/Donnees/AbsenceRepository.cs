using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class AbsenceRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IAbsenceRepository
{
    private const string Selection = """
        SELECT ab.*, m.nom AS matiere
        FROM absence ab
        JOIN enseignement en ON en.id_enseignement = ab.id_enseignement
        JOIN matiere m ON m.id_matiere = en.id_matiere
        """;

    public async Task<Absence?> GetByIdAsync(int id) =>
        (await LireAsync(Selection + " WHERE ab.id_absence = @id", Convertir, ("@id", id))).FirstOrDefault();

    public Task<List<Absence>> ListerParEtudiantAsync(int etudiantId) =>
        LireAsync(Selection + " WHERE ab.id_etudiant = @etudiant ORDER BY ab.date_absence DESC, ab.heure_debut",
            Convertir, ("@etudiant", etudiantId));

    public async Task AjouterAsync(Absence a) =>
        a.Id = await InsererAsync("""
            INSERT INTO absence (date_absence, heure_debut, duree_minutes, justifiee, motif, id_etudiant, id_enseignement)
            VALUES (@date, @heure, @duree, @justifiee, @motif, @etudiant, @enseignement)
            """,
            ("@date", a.Date.Date), ("@heure", a.HeureDebut), ("@duree", a.DureeMinutes),
            ("@justifiee", a.Justifiee), ("@motif", a.Motif),
            ("@etudiant", a.EtudiantId), ("@enseignement", a.EnseignementId));

    public Task ModifierAsync(Absence a) =>
        ExecuterAsync("""
            UPDATE absence
            SET date_absence = @date, heure_debut = @heure, duree_minutes = @duree, motif = @motif
            WHERE id_absence = @id
            """,
            ("@date", a.Date.Date), ("@heure", a.HeureDebut), ("@duree", a.DureeMinutes),
            ("@motif", a.Motif), ("@id", a.Id));

    public Task JustifierAsync(int id, string motif) =>
        ExecuterAsync("UPDATE absence SET justifiee = 1, motif = @motif WHERE id_absence = @id",
            ("@motif", motif), ("@id", id));

    public Task SupprimerAsync(int id) =>
        ExecuterAsync("DELETE FROM absence WHERE id_absence = @id", ("@id", id));

    private static Absence Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_absence"),
        Date = r.GetDateTime("date_absence"),
        HeureDebut = r.GetFieldValue<TimeSpan>("heure_debut"),
        DureeMinutes = r.GetInt32("duree_minutes"),
        Justifiee = r.GetBoolean("justifiee"),
        Motif = r.GetString("motif"),
        EtudiantId = r.GetInt32("id_etudiant"),
        EnseignementId = r.GetInt32("id_enseignement"),
        NomMatiere = r.GetString("matiere")
    };
}
