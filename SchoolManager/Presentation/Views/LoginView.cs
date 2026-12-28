namespace SchoolManager.Presentation;

public partial class LoginView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public LoginView() => InitializeComponent();

    public LoginView(LoginViewModel vm) : this()
    {
        champLogin.Lier("Text", vm, nameof(vm.Login));
        champMotDePasse.Lier("Text", vm, nameof(vm.MotDePasse));
        boutonConnecter.Lier(vm.SeConnecterCommand);
        boutonConnecter.Afficher("Text", vm, nameof(vm.TexteBouton));
        boutonOubli.Lier(vm.ChangerModeCommand);
        boutonRetour.Lier(vm.ChangerModeCommand);
        boutonDemander.Lier(vm.DemanderCommand);
        vm.PropertyChanged += (_, e) =>
        {
            if (IsDisposed) return;
            if (e.PropertyName == nameof(vm.ModeOubli)) AfficherMode(vm.ModeOubli);
            if (e.PropertyName is nameof(vm.Message) or nameof(vm.EstErreur)) AfficherMessage(vm);
        };

        // L'œil affiche ou masque le mot de passe.
        boutonVoir.Click += (_, _) =>
        {
            champMotDePasse.UseSystemPasswordChar = !champMotDePasse.UseSystemPasswordChar;
            boutonVoir.Icone = champMotDePasse.UseSystemPasswordChar ? "\uE7B3" : "\uED1A";
            champMotDePasse.Focus();
        };

        // La touche Entrée valide la connexion.
        Load += (_, _) => AfficherMode(false);
    }

    private void AfficherMessage(LoginViewModel vm)
    {
        etiquetteErreur.Text = etiquetteInfo.Text = vm.Message;
        etiquetteInfo.ForeColor = vm.EstErreur ? Color.Firebrick : Theme.Principale;
    }

    /// <summary>Passe de la connexion à la page « Mot de passe oublié », et inversement.</summary>
    private void AfficherMode(bool oubli)
    {
        titre.Text = oubli ? "Mot de passe oublié" : "Bienvenue";
        sousTitre.Text = oubli
            ? "Entrez votre login pour prévenir l'administrateur."
            : "Connectez-vous pour accéder à votre espace.";

        foreach (var controle in new Control[]
                     { etiquetteChampMotDePasse, cadreMotDePasse, boutonOubli, etiquetteErreur, boutonConnecter })
            controle.Visible = !oubli;
        foreach (var controle in new Control[] { etiquetteInfo, boutonDemander, boutonRetour })
            controle.Visible = oubli;

        // La touche Entrée valide la page affichée.
        ParentForm!.AcceptButton = oubli ? boutonDemander : boutonConnecter;
        champLogin.Focus();
    }
}