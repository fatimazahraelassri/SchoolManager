using System.Windows.Input;

namespace SchoolManager.Presentation;

public class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _auth;
    private string _login = "";
    private string _motDePasse = "";

    public LoginViewModel(IAuthService auth)
    {
        _auth = auth;
        SeConnecterCommand = Commande(SeConnecterAsync);
    }

    /// <summary>Prévient MainViewModel que la connexion a réussi.</summary>
    public event Action? ConnexionReussie;

    public string Login { get => _login; set => Modifier(ref _login, value); }

    public string MotDePasse { get => _motDePasse; set => Modifier(ref _motDePasse, value); }

    public ICommand SeConnecterCommand { get; }

    private async Task SeConnecterAsync()
    {
        await _auth.ConnecterAsync(Login, MotDePasse);
        MotDePasse = "";
        ConnexionReussie?.Invoke();
    }
}
