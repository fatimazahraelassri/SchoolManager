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

        // La touche Entrée valide la connexion.
        Load += (_, _) => ParentForm!.AcceptButton = boutonConnecter;
    }
}