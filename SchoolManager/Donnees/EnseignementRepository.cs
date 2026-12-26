using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class EnseignementRepository(IDbConnectionFactory fabrique)
    : RepositoryBase(fabrique), IEnseignementRepository
{
    private const string Selection = """
        SELECT en.*, c.nom AS classe, m.nom AS matiere, CONCAT(p.nom, ' ', p.prenom) AS enseignant
        FROM enseignement en
        JOIN classe c ON c.id_classe = en.id_classe
        JOIN matiere m ON m.id_matiere = en.id_matiere
        JOIN enseignant p ON p.id_enseignant = en.id_enseignant
        """;

    public async Task<Enseignement?> GetByIdAsync(int id) =>
        (await LireAsync(Selection + " WHERE en.id_enseignement = @id", Convertir, ("@id", id))).FirstOrDefault();

    public Task<List<Enseignement>> GetParClasseAsync(int classeId, int anneeId) =>
        LireAsync(Selection + " WHERE en.id_classe = @classe AND en.id_annee = @annee ORDER BY m.nom",
            Convertir, ("@classe", classeId), ("@annee", anneeId));

    public Task<List<Enseignement>> ListerParAnneeAsync(int anneeId) =>
        LireAsync(Selection + " WHERE en.id_annee = @annee ORDER BY c.nom, m.nom", Convertir, ("@annee", anneeId));

    public async Task AjouterAsync(Enseignement e) =>
        e.Id = await InsererAsync("""
            INSERT INTO enseignement (volume_horaire, id_enseignant, id_matiere, id_classe, id_annee)
            VALUES (@volume, @enseignant, @matiere, @classe, @annee)
            """,
            ("@volume", e.VolumeHoraire), ("@enseignant", e.EnseignantId), ("@matiere", e.MatiereId),
            ("@classe", e.ClasseId), ("@annee", e.AnneeId));

    public Task SupprimerAsync(int id) =>
        ExecuterAsync("DELETE FROM enseignement WHERE id_enseignement = @id", ("@id", id));

    private static Enseignement Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_enseignement"),
        VolumeHoraire = r.GetInt32("volume_horaire"),
        EnseignantId = r.GetInt32("id_enseignant"),
        MatiereId = r.GetInt32("id_matiere"),
        ClasseId = r.GetInt32("id_classe"),
        AnneeId = r.GetInt32("id_annee"),
        NomClasse = r.GetString("classe"),
        NomMatiere = r.GetString("matiere"),
        NomEnseignant = r.GetString("enseignant")
    };
}
