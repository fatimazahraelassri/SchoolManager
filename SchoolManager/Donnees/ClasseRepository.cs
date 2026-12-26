using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class ClasseRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IClasseRepository
{
    public Task<List<Classe>> ListerAsync() => LireAsync("SELECT * FROM classe ORDER BY nom", Convertir);

    public async Task AjouterAsync(Classe c) =>
        c.Id = await InsererAsync(
            "INSERT INTO classe (nom, niveau, capacite) VALUES (@nom, @niveau, @capacite)",
            ("@nom", c.Nom), ("@niveau", c.Niveau), ("@capacite", c.Capacite));

    public Task ModifierAsync(Classe c) =>
        ExecuterAsync(
            "UPDATE classe SET nom = @nom, niveau = @niveau, capacite = @capacite WHERE id_classe = @id",
            ("@nom", c.Nom), ("@niveau", c.Niveau), ("@capacite", c.Capacite), ("@id", c.Id));

    public Task SupprimerAsync(int id) =>
        ExecuterAsync("DELETE FROM classe WHERE id_classe = @id", ("@id", id));

    public Task<int> GetEffectifAsync(int classeId, int anneeId) =>
        CompterAsync("SELECT COUNT(*) FROM inscription WHERE id_classe = @classe AND id_annee = @annee",
            ("@classe", classeId), ("@annee", anneeId));

    private static Classe Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_classe"),
        Nom = r.GetString("nom"),
        Niveau = r.GetString("niveau"),
        Capacite = r.GetInt32("capacite")
    };
}
