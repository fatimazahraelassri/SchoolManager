using System.Windows.Input;

namespace SchoolManager.Presentation;

public class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _auth;
    private string _login = "";
    private string _motDePasse = "";
    private bool _modeOubli;
    private string _texteBouton = "Se connecter";

    public LoginViewModel(IAuthService auth)
    {
        _auth = auth;
        SeConnecterCommand = Commande(SeConnecterAsync);
        DemanderCommand = Commande(DemanderAsync);
        ChangerModeCommand = Commande(() =>
        {
            ModeOubli = !ModeOubli;
            return Task.CompletedTask;
        });
    }

    /// <summary>Prévient MainViewModel que la connexion a réussi.</summary>
    public event Action? ConnexionReussie;

    public string Login { get => _login; set => Modifier(ref _login, value); }

    public string MotDePasse { get => _motDePasse; set => Modifier(ref _motDePasse, value); }

    /// <summary>Montre que la connexion est en cours, car MySQL peut mettre du temps à répondre.</summary>
    public string TexteBouton { get => _texteBouton; private set => Modifier(ref _texteBouton, value); }

    /// <summary>Vrai quand la page « Mot de passe oublié » est affichée.</summary>
    public bool ModeOubli { get => _modeOubli; private set => Modifier(ref _modeOubli, value); }

    public ICommand SeConnecterCommand { get; }
    public ICommand DemanderCommand { get; }
    public ICommand ChangerModeCommand { get; }

    private async Task DemanderAsync()
    {
        await _auth.DemanderMotDePasseAsync(Login);
        // Même message si le login n'existe pas : on ne révèle pas quels comptes existent.
        Succes("Si ce compte existe, la demande est envoyée. Demandez votre nouveau mot de passe à l'administrateur.");
    }

    private async Task SeConnecterAsync()
    {
        TexteBouton = "Connexion en cours…";
        try
        {
            await _auth.ConnecterAsync(Login, MotDePasse);
        }
        finally
        {
            TexteBouton = "Se connecter";
        }
        MotDePasse = "";
        ConnexionReussie?.Invoke();
    }
}
