namespace SchoolManager.Presentation;

/// <summary>Une entrée du menu : son titre, l'écran à créer et les rôles autorisés.</summary>
public class PageMenu(string titre, Func<ViewModelBase> creer, params Role[] roles)
{
    public string Titre { get; } = titre;
    public ViewModelBase Creer() => creer();
    public bool EstAutorisee(Role role) => roles.Contains(role);
}
