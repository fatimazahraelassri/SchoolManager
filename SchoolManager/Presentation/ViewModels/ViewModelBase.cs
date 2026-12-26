using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SchoolManager.Presentation;

/// <summary>Base de tous les ViewModels : notification de la vue, commandes et messages.</summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    private readonly List<RelayCommand> _commandes = [];
    private string _message = "";
    private bool _estErreur;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Message { get => _message; private set => Modifier(ref _message, value); }
    public bool EstErreur { get => _estErreur; private set => Modifier(ref _estErreur, value); }

    /// <summary>Question oui/non avant une suppression.</summary>
    public static Func<string, bool> Confirmer { get; set; } = question =>
        MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        == DialogResult.Yes;

    /// <summary>Charge les données de l'écran.</summary>
    public virtual Task ChargerAsync() => Task.CompletedTask;

    public Task InitialiserAsync() => ExecuterAsync(ChargerAsync);

    protected void OnPropertyChanged([CallerMemberName] string? nom = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nom));
        // Les boutons s'activent ou se désactivent selon le nouvel état de l'écran.
        foreach (var commande in _commandes) commande.Actualiser();
    }

    /// <summary>Change la valeur d'une propriété et prévient la vue.</summary>
    protected void Modifier<T>(ref T champ, T valeur, [CallerMemberName] string? nom = null)
    {
        if (EqualityComparer<T>.Default.Equals(champ, valeur)) return;
        champ = valeur;
        OnPropertyChanged(nom);
    }

    protected RelayCommand Commande(Func<Task> action, Func<bool>? peutExecuter = null)
    {
        var commande = new RelayCommand(_ =>
        {
            Message = "";
            return ExecuterAsync(action);
        }, peutExecuter);
        _commandes.Add(commande);
        return commande;
    }

    /// <summary>Exécute une action et affiche l'erreur éventuelle au lieu d'arrêter l'application.</summary>
    protected async Task ExecuterAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (MetierException ex)
        {
            Afficher(ex.Message, true);
        }
        catch (Exception ex)
        {
            Afficher("Erreur inattendue : " + ex.Message, true);
        }
    }

    protected void Succes(string message) => Afficher(message, false);

    private void Afficher(string message, bool erreur)
    {
        EstErreur = erreur;
        Message = message;
    }

    protected static void Remplir<T>(BindingList<T> cible, IEnumerable<T> source)
    {
        // La vue est prévenue une seule fois, quand la liste est complète.
        cible.RaiseListChangedEvents = false;
        cible.Clear();
        foreach (var element in source) cible.Add(element);
        cible.RaiseListChangedEvents = true;
        cible.ResetBindings();
    }

    // Lecture des champs saisis, avec un message clair en cas d'erreur

    protected static int LireEntier(string texte, string champ) =>
        int.TryParse(texte.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var valeur)
            ? valeur
            : throw new MetierException($"{champ} : entrez un nombre entier.");

    /// <summary>Accepte la virgule et le point : 12,5 ou 12.5.</summary>
    protected static decimal LireDecimal(string texte, string champ) =>
        decimal.TryParse(texte.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var valeur)
            ? valeur
            : throw new MetierException($"{champ} : entrez un nombre, par exemple 12,5.");

    /// <summary>Écrit un nombre avec une virgule : 12,5.</summary>
    public static string EcrireDecimal(decimal valeur) => valeur.ToString("0.##", CultureInfo.GetCultureInfo("fr-FR"));

    protected static TimeSpan LireHeure(string texte, string champ) =>
        TimeSpan.TryParseExact(texte.Trim(), [@"h\:mm", @"hh\:mm"], CultureInfo.InvariantCulture, out var valeur)
            ? valeur
            : throw new MetierException($"{champ} : entrez une heure, par exemple 08:30.");
}
