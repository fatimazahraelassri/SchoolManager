using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

public class MainViewModel : ViewModelBase
{
    private readonly IAuthService _auth;
    private readonly IReadOnlyList<PageMenu> _pages;
    private ViewModelBase _vueCourante;
    private PageMenu? _pageCourante;

    public MainViewModel(IAuthService auth, IReadOnlyList<PageMenu> pages)
    {
        (_auth, _pages) = (auth, pages);
        NaviguerCommand = new RelayCommand(page => NaviguerAsync((PageMenu)page!));
        DeconnecterCommand = Commande(() => { Deconnecter(); return Task.CompletedTask; });
        _vueCourante = CreerLogin();
    }

    public BindingList<PageMenu> Menu { get; } = [];

    /// <summary>Écran affiché ; Form1 associe chaque ViewModel à sa vue.</summary>
    public ViewModelBase VueCourante { get => _vueCourante; private set => Modifier(ref _vueCourante, value); }

    /// <summary>Page ouverte, mise en évidence dans le menu.</summary>
    public PageMenu? PageCourante { get => _pageCourante; private set => Modifier(ref _pageCourante, value); }

    public bool EstConnecte => _auth.UtilisateurConnecte is not null;
    public string NomUtilisateur => _auth.UtilisateurConnecte is { } u ? $"{u.Login} ({u.Role})" : "";

    public ICommand NaviguerCommand { get; }
    public ICommand DeconnecterCommand { get; }

    private LoginViewModel CreerLogin()
    {
        var login = new LoginViewModel(_auth);
        login.ConnexionReussie += async () =>
        {
            Remplir(Menu, _pages.Where(p => p.EstAutorisee(_auth.UtilisateurConnecte!.Role)));
            ActualiserSession();
            await NaviguerAsync(Menu[0]);
        };
        return login;
    }

    private Task NaviguerAsync(PageMenu page)
    {
        PageCourante = page;
        VueCourante = page.Creer();
        return VueCourante.InitialiserAsync();
    }

    private void Deconnecter()
    {
        _auth.Deconnecter();
        Menu.Clear();
        ActualiserSession();
        VueCourante = CreerLogin();
    }

    private void ActualiserSession()
    {
        OnPropertyChanged(nameof(EstConnecte));
        OnPropertyChanged(nameof(NomUtilisateur));
    }
}
