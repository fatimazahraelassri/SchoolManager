using System.ComponentModel;

namespace SchoolManager.Presentation;

/// <summary>Suivi pédagogique : l'enseignant consulte ses classes et leurs étudiants.</summary>
public class MesClassesViewModel(IClasseService classes, IEtudiantService etudiants) : ViewModelBase
{
    private Enseignement? _selection;

    public BindingList<Enseignement> Enseignements { get; } = [];
    public BindingList<Etudiant> Etudiants { get; } = [];

    public Enseignement? Selection
    {
        get => _selection;
        set
        {
            Modifier(ref _selection, value);
            Etudiants.Clear();
            if (value is not null) _ = ExecuterAsync(() => ChargerEtudiantsAsync(value));
        }
    }

    public override async Task ChargerAsync()
    {
        var annee = await classes.GetAnneeActiveAsync();
        Remplir(Enseignements, await classes.ListerEnseignementsAccessiblesAsync(annee.Id));
        Selection = Enseignements.FirstOrDefault();
    }

    private async Task ChargerEtudiantsAsync(Enseignement enseignement)
    {
        var liste = await etudiants.ListerParClasseAsync(enseignement.ClasseId, enseignement.AnneeId);
        if (Selection == enseignement) Remplir(Etudiants, liste);
    }
}
