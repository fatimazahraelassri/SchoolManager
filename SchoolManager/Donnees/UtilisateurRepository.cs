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
