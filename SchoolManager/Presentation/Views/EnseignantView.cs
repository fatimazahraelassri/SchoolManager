namespace SchoolManager.Presentation;

public partial class EnseignantView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public EnseignantView() => InitializeComponent();

    public EnseignantView(EnseignantViewModel vm) : this()
    {
        var formulaire = Liaisons.CreerSource(vm, nameof(vm.Formulaire), () => vm.Formulaire);
        champNom.Lier("Text", formulaire, nameof(Enseignant.Nom));
        champPrenom.Lier("Text", formulaire, nameof(Enseignant.Prenom));
        champNaissance.Lier("Value", formulaire, nameof(Enseignant.DateNaissance));
        champTelephone.Lier("Text", formulaire, nameof(Enseignant.Telephone));
        champEmail.Lier("Text", formulaire, nameof(Enseignant.Email));
        champSpecialite.Lier("Text", formulaire, nameof(Enseignant.Specialite));
        champEmbauche.Lier("Value", formulaire, nameof(Enseignant.DateEmbauche));

        grille.Lier(vm.Enseignants, vm, nameof(vm.Selection), () => vm.Selection, e => vm.Selection = e);

        boutonEnregistrer.Lier(vm.EnregistrerCommand);
        boutonNouveau.Lier(vm.NouveauCommand);
        boutonSupprimer.Lier(vm.SupprimerCommand);
    }
}
