using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

public class MatiereViewModel : ViewModelBase
{
    private readonly IMatiereService _service;
    private Matiere? _selection;
    private Matiere _formulaire = new();
    private string _coefficient = "1";

    public MatiereViewModel(IMatiereService service)
    {
        _service = service;
        NouveauCommand = Commande(() => { Selection = null; return Task.CompletedTask; });
        EnregistrerCommand = Commande(EnregistrerAsync);
        SupprimerCommand = Commande(SupprimerAsync, () => Selection is not null);
    }

    public BindingList<Matiere> Matieres { get; } = [];
    public Matiere Formulaire { get => _formulaire; private set => Modifier(ref _formulaire, value); }
    public string Coefficient { get => _coefficient; set => Modifier(ref _coefficient, value); }

    public Matiere? Selection
    {
        get => _selection;
        set
        {
            Modifier(ref _selection, value);
            Formulaire = value?.Copier() ?? new Matiere();
            Coefficient = EcrireDecimal(Formulaire.Coefficient);
        }
    }

    public ICommand NouveauCommand { get; }
    public ICommand EnregistrerCommand { get; }
    public ICommand SupprimerCommand { get; }

    public override async Task ChargerAsync() => Remplir(Matieres, await _service.ListerAsync());

    private async Task EnregistrerAsync()
    {
        Formulaire.Coefficient = LireDecimal(Coefficient, "Coefficient");
        await _service.EnregistrerAsync(Formulaire);
        var id = Formulaire.Id;
        await ChargerAsync();
        Selection = Matieres.FirstOrDefault(m => m.Id == id);
        Succes("Matière enregistrée.");
    }

    private async Task SupprimerAsync()
    {
        if (!Confirmer($"Supprimer définitivement la matière {Selection!.Nom} ?")) return;
        await _service.SupprimerAsync(Selection.Id);
        await ChargerAsync();
        Selection = null;
        Succes("Matière supprimée.");
    }
}
