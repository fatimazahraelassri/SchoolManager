using System.Data.Common;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace SchoolManager.Donnees;

/// <summary>Ouvre les connexions MySQL (remplace SqliteConnectionFactory du diagramme).</summary>
public class MySqlConnectionFactory(string chaineConnexion) : IDbConnectionFactory
{
    /// <summary>Lit la chaîne de connexion dans appsettings.json.</summary>
    public static MySqlConnectionFactory DepuisFichier(string chemin)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(chemin));
        return new MySqlConnectionFactory(json.RootElement.GetProperty("ConnexionMySql").GetString()!);
    }

    public async Task<DbConnection> OuvrirAsync()
    {
        var connexion = new MySqlConnection(chaineConnexion);
        try
        {
            await connexion.OpenAsync();
            return connexion;
        }
        catch
        {
            await connexion.DisposeAsync();
            throw;
        }
    }
}