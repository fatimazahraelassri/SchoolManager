using System.Data.Common;
using MySqlConnector;

namespace SchoolManager.Donnees;

/// <summary>
/// Code ADO.NET commun à tous les repositories.
/// Les valeurs passent toujours par des paramètres (@nom) : cela évite les injections SQL.
/// </summary>
public abstract class RepositoryBase(IDbConnectionFactory fabrique)
{
    /// <summary>Exécute un SELECT et convertit chaque ligne en objet.</summary>
    protected Task<List<T>> LireAsync<T>(string sql, Func<DbDataReader, T> convertir,
        params (string Nom, object Valeur)[] parametres) =>
        AvecCommandeAsync(sql, parametres, async commande =>
        {
            var resultat = new List<T>();
            await using var lecteur = await commande.ExecuteReaderAsync();
            while (await lecteur.ReadAsync())
                resultat.Add(convertir(lecteur));
            return resultat;
        });

    /// <summary>Exécute un INSERT, UPDATE ou DELETE.</summary>
    protected Task<int> ExecuterAsync(string sql, params (string Nom, object Valeur)[] parametres) =>
        AvecCommandeAsync(sql, parametres, commande => commande.ExecuteNonQueryAsync());

    /// <summary>Exécute un INSERT et renvoie l'identifiant créé.</summary>
    protected Task<int> InsererAsync(string sql, params (string Nom, object Valeur)[] parametres) =>
        CompterAsync(sql + "; SELECT LAST_INSERT_ID();", parametres);

    /// <summary>Exécute une requête qui renvoie un seul nombre.</summary>
    protected Task<int> CompterAsync(string sql, params (string Nom, object Valeur)[] parametres) =>
        AvecCommandeAsync(sql, parametres, async commande => Convert.ToInt32(await commande.ExecuteScalarAsync()));

    private async Task<T> AvecCommandeAsync<T>(string sql, (string Nom, object Valeur)[] parametres,
        Func<DbCommand, Task<T>> action)
    {
        try
        {
            await using var connexion = await fabrique.OuvrirAsync();
            await using var commande = connexion.CreateCommand();
            commande.CommandText = sql;
            foreach (var (nom, valeur) in parametres)
            {
                var parametre = commande.CreateParameter();
                parametre.ParameterName = nom;
                parametre.Value = valeur;
                commande.Parameters.Add(parametre);
            }
            return await action(commande);
        }
        catch (MySqlException ex)
        {
            throw new MetierException(Traduire(ex), ex);
        }
    }

    private static string Traduire(MySqlException ex) => ex.ErrorCode switch
    {
        MySqlErrorCode.DuplicateKeyEntry => "Cet enregistrement existe déjà.",
        MySqlErrorCode.RowIsReferenced or MySqlErrorCode.RowIsReferenced2 =>
            "Suppression impossible : d'autres données utilisent cet élément.",
        MySqlErrorCode.UnableToConnectToHost =>
            "Connexion à MySQL impossible : vérifiez que WAMP est démarré et le port dans appsettings.json.",
        MySqlErrorCode.AccessDenied => "MySQL refuse l'accès : vérifiez l'utilisateur et le mot de passe dans appsettings.json.",
        MySqlErrorCode.UnknownDatabase => "La base schoolmanager n'existe pas : importez les scripts SQL.",
        MySqlErrorCode.NoSuchTable =>
            "Une table manque dans la base : importez 04_mot_de_passe_oublie.sql dans phpMyAdmin.",
        _ => "Erreur de base de données : " + ex.Message
    };
}
