namespace SchoolManager.Presentation;

public partial class UtilisateurView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public UtilisateurView() => InitializeComponent();

    public UtilisateurView(UtilisateurViewModel vm) : this()
    {
        grille.Lier(vm.Utilisateurs, vm, nameof(vm.Selection), () => vm.Selection, u => vm.Selection = u);

        champLogin.Lier("Text", vm, nameof(vm.Login));
        champMotDePasse.Lier("Text", vm, nameof(vm.MotDePasse));
        choixRole.Lier(vm.Roles, vm.RoleChoisi, r => vm.RoleChoisi = r);
        choixEnseignant.Lier(vm.Enseignants, nameof(Enseignant.NomComplet), vm, nameof(vm.EnseignantLie),
            () => vm.EnseignantLie, e => vm.EnseignantLie = e);
        choixEnseignant.Afficher("Enabled", vm, nameof(vm.EstEnseignant));

        etiquetteNouveau.Afficher("Text", vm, nameof(vm.CompteChoisi));
        champNouveau.Lier("Text", vm, nameof(vm.NouveauMotDePasse));

        boutonChanger.Lier(vm.ChangerMotDePasseCommand);
        boutonCreer.Lier(vm.CreerCommand);
        boutonDesactiver.Lier(vm.DesactiverCommand);
    }
}
