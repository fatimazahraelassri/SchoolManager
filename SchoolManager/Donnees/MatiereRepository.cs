using System.Data;
using System.Data.Common;

namespace SchoolManager.Donnees;

public class MatiereRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IMatiereRepository
{
    public Task<List<Matiere>> ListerAsync() => LireAsync("SELECT * FROM matiere ORDER BY nom", Convertir);

    public async Task AjouterAsync(Matiere m) =>
        m.Id = await InsererAsync(
            "INSERT INTO matiere (code, nom, coefficient) VALUES (@code, @nom, @coefficient)",
            ("@code", m.Code), ("@nom", m.Nom), ("@coefficient", m.Coefficient));

    public Task ModifierAsync(Matiere m) =>
        ExecuterAsync(
            "UPDATE matiere SET code = @code, nom = @nom, coefficient = @coefficient WHERE id_matiere = @id",
            ("@code", m.Code), ("@nom", m.Nom), ("@coefficient", m.Coefficient), ("@id", m.Id));

    public Task SupprimerAsync(int id) =>
        ExecuterAsync("DELETE FROM matiere WHERE id_matiere = @id", ("@id", id));

    private static Matiere Convertir(DbDataReader r) => new()
    {
        Id = r.GetInt32("id_matiere"),
        Code = r.GetString("code"),
        Nom = r.GetString("nom"),
        Coefficient = r.GetDecimal("coefficient")
    };
}
