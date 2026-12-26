using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class EnseignantRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IEnseignantRepository
{
    public Task<List<Enseignant>> ListerAsync() =>
        LireAsync("SELECT * FROM enseignant ORDER BY nom, prenom", Convertir);

    public async Task AjouterAsync(Enseignant e) =>
        e.Id = await InsererAsync("""
            INSERT INTO enseignant (nom, prenom, date_naissance, telephone, email, specialite, date_embauche)
            VALUES (@nom, @prenom, @naissance, @telephone, @email, @specialite, @embauche)
            """, Parametres(e));

    public Task ModifierAsync(Enseignant e) =>
        ExecuterAsync("""
            UPDATE enseignant
            SET nom = @nom, prenom = @prenom, date_naissance = @naissance, telephone = @telephone,
                email = @email, specialite = @specialite, date_embauche = @embauche
            WHERE id_enseignant = @id
            """, [.. Parametres(e), ("@id", e.Id)]);

    public Task SupprimerAsync(int id) =>
        ExecuterAsync("DELETE FROM enseignant WHERE id_enseignant = @id", ("@id", id));

    private static (string, object)[] Parametres(Enseignant e) =>
    [
        ("@nom", e.Nom), ("@prenom", e.Prenom), ("@naissance", e.DateNaissance.Date),
        ("@telephone", e.Telephone), ("@email", e.Email),
        ("@specialite", e.Specialite), ("@embauche", e.DateEmbauche.Date)
    ];

    private static Enseignant Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_enseignant"),
        Nom = r.GetString("nom"),
        Prenom = r.GetString("prenom"),
        DateNaissance = r.GetDateTime("date_naissance"),
        Telephone = r.GetString("telephone"),
        Email = r.GetString("email"),
        Specialite = r.GetString("specialite"),
        DateEmbauche = r.GetDateTime("date_embauche")
    };
}
