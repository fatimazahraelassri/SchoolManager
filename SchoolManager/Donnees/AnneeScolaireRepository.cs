using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class AnneeScolaireRepository(IDbConnectionFactory fabrique)
    : RepositoryBase(fabrique), IAnneeScolaireRepository
{
    public Task<List<AnneeScolaire>> ListerAsync() =>
        LireAsync("SELECT * FROM annee_scolaire ORDER BY libelle DESC", Convertir);

    public async Task AjouterAsync(AnneeScolaire a) =>
        a.Id = await InsererAsync(
            "INSERT INTO annee_scolaire (libelle, est_active) VALUES (@libelle, @active)",
            ("@libelle", a.Libelle), ("@active", a.EstActive));

    /// <summary>Une seule requête active l'année choisie et désactive toutes les autres.</summary>
    public Task ActiverAsync(int id) =>
        ExecuterAsync("UPDATE annee_scolaire SET est_active = (id_annee = @id)", ("@id", id));

    private static AnneeScolaire Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_annee"),
        Libelle = r.GetString("libelle"),
        EstActive = r.GetBoolean("est_active")
    };
}
