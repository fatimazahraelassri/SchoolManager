using System.Security.Cryptography;

namespace SchoolManager.Donnees;

/// <summary>
/// Hachage PBKDF2-SHA256 avec un sel aléatoire : deux mots de passe identiques donnent
/// deux hash différents, et on ne peut pas retrouver le mot de passe à partir du hash.
/// Format enregistré : iterations.sel.hash
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    private const int Iterations = 210_000;
    private const int TailleSel = 16;
    private const int TailleHash = 32;

    public string Hacher(string motDePasse)
    {
        var sel = RandomNumberGenerator.GetBytes(TailleSel);
        var hash = Calculer(motDePasse, sel, Iterations);
        return $"{Iterations}.{Convert.ToBase64String(sel)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verifier(string motDePasse, string hash)
    {
        var parties = hash.Split('.');
        if (parties.Length != 3) return false;

        var calcule = Calculer(motDePasse, Convert.FromBase64String(parties[1]), int.Parse(parties[0]));
        // Comparaison en temps constant : la durée ne donne aucun indice.
        return CryptographicOperations.FixedTimeEquals(calcule, Convert.FromBase64String(parties[2]));
    }

    private static byte[] Calculer(string motDePasse, byte[] sel, int iterations) =>
        Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, iterations, HashAlgorithmName.SHA256, TailleHash);
}
