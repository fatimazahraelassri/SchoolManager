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
    private Role _role = Role.Secretaire;

    public UtilisateurViewModel(IUtilisateurService utilisateurs, IEnseignantService enseignants)
    {
        (_utilisateurs, _enseignants) = (utilisateurs, enseignants);
        CreerCommand = Commande(CreerAsync);
        DesactiverCommand = Commande(DesactiverAsync, () => Selection is { Actif: true });
    }

    public BindingList<Utilisateur> Utilisateurs { get; } = [];
    public BindingList<Enseignant> Enseignants { get; } = [];
    public Role[] Roles { get; } = Enum.GetValues<Role>();

    public Utilisateur? Selection { get => _selection; set => Modifier(ref _selection, value); }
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

    public override async Task ChargerAsync()
    {
        Remplir(Utilisateurs, await _utilisateurs.ListerAsync());
        Remplir(Enseignants, await _enseignants.ListerAsync());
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

    private async Task DesactiverAsync()
    {
        if (!Confirmer($"Désactiver le compte {Selection!.Login} ?")) return;
        await _utilisateurs.DesactiverAsync(Selection.Id);
        await ChargerAsync();
        Succes("Compte désactivé.");
    }
}
