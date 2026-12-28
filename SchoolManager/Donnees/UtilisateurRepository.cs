using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class UtilisateurRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IUtilisateurRepository
{
    public Task<List<Utilisateur>> ListerAsync() => LireAsync("SELECT * FROM utilisateur ORDER BY login", Convertir);

    public async Task<Utilisateur?> GetParLoginAsync(string login) =>
        (await LireAsync("SELECT * FROM utilisateur WHERE login = @login", Convertir, ("@login", login)))
        .FirstOrDefault();

    public async Task AjouterAsync(Utilisateur u) =>
        u.Id = await InsererAsync("""
            INSERT INTO utilisateur (login, mot_de_passe_hash, role, actif, id_enseignant)
            VALUES (@login, @hash, @role, @actif, @enseignant)
            """,
            ("@login", u.Login), ("@hash", u.MotDePasseHash), ("@role", u.Role.ToString()),
            ("@actif", u.Actif), ("@enseignant", (object?)u.EnseignantId ?? DBNull.Value));

    public Task DesactiverAsync(int id) =>
        ExecuterAsync("UPDATE utilisateur SET actif = 0 WHERE id_utilisateur = @id", ("@id", id));

    public Task DemanderMotDePasseAsync(string login) => ExecuterAsync("""
        INSERT INTO demande_mot_de_passe (id_utilisateur)
        SELECT id_utilisateur FROM utilisateur WHERE login = @login AND actif = 1
        ON DUPLICATE KEY UPDATE date_demande = CURRENT_TIMESTAMP
        """, ("@login", login));

    public Task<List<int>> ListerDemandesAsync() =>
        LireAsync("SELECT id_utilisateur FROM demande_mot_de_passe", r => r.GetInt32("id_utilisateur"));

    // Les deux modifications réussissent ensemble ou pas du tout.
    public Task ChangerMotDePasseAsync(int id, string hash) => ExecuterAsync("""
        START TRANSACTION;
        UPDATE utilisateur SET mot_de_passe_hash = @hash WHERE id_utilisateur = @id;
        DELETE FROM demande_mot_de_passe WHERE id_utilisateur = @id;
        COMMIT;
        """, ("@hash", hash), ("@id", id));

    private static Utilisateur Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_utilisateur"),
        Login = r.GetString("login"),
        MotDePasseHash = r.GetString("mot_de_passe_hash"),
        Role = Enum.Parse<Role>(r.GetString("role")),
        Actif = r.GetBoolean("actif"),
        EnseignantId = r.IsDBNull("id_enseignant") ? null : r.GetInt32("id_enseignant")
    };
}
