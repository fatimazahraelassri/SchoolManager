namespace SchoolManager.Domaine;

/// <summary>Erreur dont le message peut être montré directement à l'utilisateur.</summary>
public class MetierException(string message, Exception? cause = null) : Exception(message, cause);
