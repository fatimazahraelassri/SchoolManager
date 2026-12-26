using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

public class EnseignantViewModel : ViewModelBase
{
    private readonly IEnseignantService _service;
    private Enseignant? _selection;
    private Enseignant _formulaire = Nouveau();

    public EnseignantViewModel(IEnseignantService service)
    {
        _service = service;
        NouveauCommand = Commande(() => { Selection = null; return Task.CompletedTask; });
        EnregistrerCommand = Commande(EnregistrerAsync);
        SupprimerCommand = Commande(SupprimerAsync, () => Selection is not null);
    }

    public BindingList<Enseignant> Enseignants { get; } = [];

    /// <summary>Copie modifiable : la liste ne change qu'après l'enregistrement.</summary>
    public Enseignant Formulaire { get => _formulaire; private set => Modifier(ref _formulaire, value); }

    public Enseignant? Selection
    {
        get => _selection;
        set
        {
            Modifier(ref _selection, value);
            Formulaire = value?.Copier() ?? Nouveau();
        }
    }

    public ICommand NouveauCommand { get; }
    public ICommand EnregistrerCommand { get; }
    public ICommand SupprimerCommand { get; }

    public override async Task ChargerAsync() => Remplir(Enseignants, await _service.ListerAsync());

    private async Task EnregistrerAsync()
    {
        await _service.EnregistrerAsync(Formulaire);
        var id = Formulaire.Id;
        await ChargerAsync();
        Selection = Enseignants.FirstOrDefault(e => e.Id == id);
        Succes("Enseignant enregistré.");
    }

    private async Task SupprimerAsync()
    {
        if (!Confirmer($"Supprimer définitivement {Selection!.NomComplet} ?")) return;
        await _service.SupprimerAsync(Selection.Id);
        await ChargerAsync();
        Selection = null;
        Succes("Enseignant supprimé.");
    }

    private static Enseignant Nouveau() => new() { DateNaissance = DateTime.Today.AddYears(-30) };
}
