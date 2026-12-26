using System.Data.Common;

namespace SchoolManager.Donnees;

public interface IDbConnectionFactory
{
    Task<DbConnection> OuvrirAsync();
}