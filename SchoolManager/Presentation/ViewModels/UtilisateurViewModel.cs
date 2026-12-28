using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

public class UtilisateurViewModel : ViewModelBase
{
    private readonly IUtilisateurService _utilisateurs;
    private readonly IEnseignantService _enseignants;
    private Utilisateur? _selection;
    private Enseignant? _enseignant;
    private string _login = "";
    private string _motDePasse = "";
    private string _nouveauMotDePasse = "";
    private Role _role = Role.Secretaire;

    public UtilisateurViewModel(IUtilisateurService utilisateurs, IEnseignantService enseignants)
    {
        (_utilisateurs, _enseignants) = (utilisateurs, enseignants);
        CreerCommand = Commande(CreerAsync);
        DesactiverCommand = Commande(DesactiverAsync, () => Selection is { Actif: true });
        ChangerMotDePasseCommand = Commande(ChangerMotDePasseAsync, () => Selection is { Actif: true });
    }

    public BindingList<Utilisateur> Utilisateurs { get; } = [];
    public BindingList<Enseignant> Enseignants { get; } = [];
    public Role[] Roles { get; } = Enum.GetValues<Role>();

    public Utilisateur? Selection
    {
        get => _selection;
        set
        {
            Modifier(ref _selection, value);
            OnPropertyChanged(nameof(CompteChoisi));
        }
    }

    public string CompteChoisi => Selection is null
        ? "Choisissez un compte dans la liste"
        : $"Nouveau mot de passe de {Selection.Login} (8 caractères min.)";

    public string NouveauMotDePasse { get => _nouveauMotDePasse; set => Modifier(ref _nouveauMotDePasse, value); }
    public string Login { get => _login; set => Modifier(ref _login, value); }
    public Enseignant? EnseignantLie { get => _enseignant; set => Modifier(ref _enseignant, value); }
    public string MotDePasse { get => _motDePasse; set => Modifier(ref _motDePasse, value); }

    public Role RoleChoisi
    {
        get => _role;
        set
        {
            Modifier(ref _role, value);
            OnPropertyChanged(nameof(EstEnseignant));
        }
    }

    public bool EstEnseignant => RoleChoisi == Role.Enseignant;

    public ICommand CreerCommand { get; }
    public ICommand DesactiverCommand { get; }
    public ICommand ChangerMotDePasseCommand { get; }

    public override async Task ChargerAsync()
    {
        Remplir(Utilisateurs, await _utilisateurs.ListerAsync());
        Remplir(Enseignants, await _enseignants.ListerAsync());

        // Demandes « Mot de passe oublié ? » en attente
        var demandes = await _utilisateurs.ListerDemandesAsync();
        if (demandes.Count == 0) return;
        foreach (var utilisateur in Utilisateurs) utilisateur.DemandeMotDePasse = demandes.Contains(utilisateur.Id);
        Utilisateurs.ResetBindings();
        Succes($"{demandes.Count} demande(s) de nouveau mot de passe en attente.");
    }

    private async Task CreerAsync()
    {
        await _utilisateurs.CreerAsync(
            new Utilisateur { Login = Login, Role = RoleChoisi, EnseignantId = EnseignantLie?.Id }, MotDePasse);
        Login = "";
        MotDePasse = "";
        await ChargerAsync();
        Succes("Compte créé.");
    }

    private async Task ChangerMotDePasseAsync()
    {
        var login = Selection!.Login;
        await _utilisateurs.ChangerMotDePasseAsync(Selection.Id, NouveauMotDePasse);
        NouveauMotDePasse = "";
        await ChargerAsync();
        Succes($"Mot de passe de {login} changé.");
    }

    private async Task DesactiverAsync()
    {
        if (!Confirmer($"Désactiver le compte {Selection!.Login} ?")) return;
        await _utilisateurs.DesactiverAsync(Selection.Id);
        await ChargerAsync();
        Succes("Compte désactivé.");
    }
}
