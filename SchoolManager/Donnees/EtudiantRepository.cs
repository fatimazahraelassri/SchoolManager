using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class EtudiantRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IEtudiantRepository
{
    private const string Selection = """
        SELECT e.*, c.nom AS classe_actuelle
        FROM etudiant e
        LEFT JOIN (inscription i
                   JOIN annee_scolaire a ON a.id_annee = i.id_annee AND a.est_active = 1
                   JOIN classe c ON c.id_classe = i.id_classe)
               ON i.id_etudiant = e.id_etudiant
        """;

    public async Task<Etudiant?> GetByIdAsync(int id) =>
        (await LireAsync(Selection + " WHERE e.id_etudiant = @id", Convertir, ("@id", id))).FirstOrDefault();

    public Task<List<Etudiant>> RechercherAsync(string critere) =>
        LireAsync(Selection + """
             WHERE e.nom LIKE @critere OR e.prenom LIKE @critere OR e.matricule LIKE @critere
            ORDER BY e.nom, e.prenom
            """, Convertir, ("@critere", $"%{critere}%"));

    public Task<List<Etudiant>> ListerParClasseAsync(int classeId, int anneeId) =>
        LireAsync("""
            SELECT e.*, c.nom AS classe_actuelle
            FROM etudiant e
            JOIN inscription i ON i.id_etudiant = e.id_etudiant
            JOIN classe c ON c.id_classe = i.id_classe
            WHERE i.id_classe = @classe AND i.id_annee = @annee
            ORDER BY e.nom, e.prenom
            """, Convertir, ("@classe", classeId), ("@annee", anneeId));

    public async Task AjouterAsync(Etudiant e) =>
        e.Id = await InsererAsync("""
            INSERT INTO etudiant (matricule, nom, prenom, date_naissance, telephone, email, adresse)
            VALUES (@matricule, @nom, @prenom, @naissance, @telephone, @email, @adresse)
            """, Parametres(e));

    public Task ModifierAsync(Etudiant e) =>
        ExecuterAsync("""
            UPDATE etudiant
            SET matricule = @matricule, nom = @nom, prenom = @prenom, date_naissance = @naissance,
                telephone = @telephone, email = @email, adresse = @adresse
            WHERE id_etudiant = @id
            """, [.. Parametres(e), ("@id", e.Id)]);

    public Task SupprimerAsync(int id) =>
        ExecuterAsync("DELETE FROM etudiant WHERE id_etudiant = @id", ("@id", id));

    private static (string, object)[] Parametres(Etudiant e) =>
    [
        ("@matricule", e.Matricule), ("@nom", e.Nom), ("@prenom", e.Prenom),
        ("@naissance", e.DateNaissance.Date), ("@telephone", e.Telephone),
        ("@email", e.Email), ("@adresse", e.Adresse)
    ];

    private static Etudiant Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_etudiant"),
        Matricule = r.GetString("matricule"),
        Nom = r.GetString("nom"),
        Prenom = r.GetString("prenom"),
        DateNaissance = r.GetDateTime("date_naissance"),
        Telephone = r.GetString("telephone"),
        Email = r.GetString("email"),
        Adresse = r.GetString("adresse"),
        ClasseActuelle = r.IsDBNull("classe_actuelle") ? "" : r.GetString("classe_actuelle")
    };
}
