using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

/// <summary>Méthodes communes qui relient les contrôles Windows Forms aux ViewModels (DataBinding).</summary>
public static class Liaisons
{
    /// <summary>Relie une propriété du contrôle à une propriété du ViewModel, dans les deux sens.</summary>
    public static void Lier(this Control controle, string propriete, object source, string membre) =>
        controle.DataBindings.Add(propriete, source, membre, true, DataSourceUpdateMode.OnPropertyChanged);

    /// <summary>Affiche une propriété du ViewModel sans jamais la modifier.</summary>
    public static void Afficher(this Control controle, string propriete, object source, string membre) =>
        controle.DataBindings.Add(propriete, source, membre, true, DataSourceUpdateMode.Never);

    /// <summary>Relie un bouton à une commande ; le bouton devient gris quand elle est indisponible.</summary>
    public static void Lier(this Button bouton, ICommand commande)
    {
        var couleur = bouton.BackColor;
        bouton.EnabledChanged += (_, _) => bouton.BackColor = bouton.Enabled ? couleur : Color.Gainsboro;
        bouton.Command = commande;
    }

    /// <summary>
    /// Source de données d'un formulaire de saisie. Elle change d'objet quand
    /// la propriété Formulaire du ViewModel change.
    /// </summary>
    public static BindingSource CreerSource(INotifyPropertyChanged vm, string propriete, Func<object> lire)
    {
        var source = new BindingSource { DataSource = lire() };
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == propriete) source.DataSource = lire();
        };
        return source;
    }

    /// <summary>Affiche une liste sans gérer la sélection.</summary>
    public static void Lier<T>(this DataGridView grille, BindingList<T> liste)
    {
        grille.AutoGenerateColumns = false;
        grille.DataSource = liste;
    }

    /// <summary>Affiche une liste et relie la ligne sélectionnée à une propriété du ViewModel.</summary>
    public static void Lier<T>(this DataGridView grille, BindingList<T> liste, INotifyPropertyChanged vm,
        string propriete, Func<T?> lire, Action<T?> ecrire) where T : class
    {
        // Windows Forms sélectionne seul la première ligne d'une liste rechargée :
        // miseAJour permet d'ignorer ces changements qui ne viennent pas de l'utilisateur.
        var miseAJour = true;

        void MontrerSelection()
        {
            if (grille.IsDisposed) return;
            miseAJour = true;
            var selection = lire();
            if (selection is not null && !liste.Contains(selection))
            {
                ecrire(null);
                selection = lire();
            }

            var ligne = grille.Rows.Cast<DataGridViewRow>().FirstOrDefault(l => l.DataBoundItem == selection);
            if (selection is null || ligne is null)
            {
                grille.CurrentCell = null;
                grille.ClearSelection();
            }
            else if (grille.CurrentRow != ligne)
            {
                grille.CurrentCell = ligne.Cells[0];
            }
            miseAJour = false;
        }

        liste.ListChanged += (_, _) => miseAJour = true;
        grille.BindingContext = new BindingContext();
        grille.Lier(liste);
        liste.ListChanged += (_, _) => MontrerSelection();

        grille.HandleCreated += (_, _) => grille.BeginInvoke(MontrerSelection);
        grille.CurrentCellChanged += (_, _) =>
        {
            if (!miseAJour && grille.CurrentRow?.DataBoundItem is T element && element != lire()) ecrire(element);
        };
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == propriete && !miseAJour) MontrerSelection();
        };
    }

    /// <summary>Remplit une liste déroulante et relie l'élément choisi à une propriété du ViewModel.</summary>
    public static void Lier<T>(this ComboBox combo, BindingList<T> liste, string affichage,
        INotifyPropertyChanged vm, string propriete, Func<T?> lire, Action<T?> ecrire) where T : class
    {
        var miseAJour = false;

        void MontrerSelection()
        {
            miseAJour = true;
            combo.SelectedItem = lire();
            if (lire() is null) combo.SelectedIndex = -1;
            miseAJour = false;
        }

        void Remplir()
        {
            if (combo.IsDisposed) return;
            miseAJour = true;
            combo.Items.Clear();
            combo.Items.AddRange([.. liste]);
            if (lire() is { } choix && !liste.Contains(choix)) ecrire(null);
            MontrerSelection();
        }

        combo.DisplayMember = affichage;
        Remplir();
        liste.ListChanged += (_, _) => Remplir();
        combo.SelectedIndexChanged += (_, _) =>
        {
            if (!miseAJour) ecrire(combo.SelectedItem as T);
        };
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == propriete && !miseAJour && !combo.IsDisposed) MontrerSelection();
        };
    }

    /// <summary>Liste déroulante de choix fixes (jours, périodes, rôles).</summary>
    public static void Lier<T>(this ComboBox combo, IEnumerable<T> choix, T valeur, Action<T> ecrire) where T : notnull
    {
        foreach (var element in choix) combo.Items.Add(element);
        combo.SelectedItem = valeur;
        combo.SelectedIndexChanged += (_, _) =>
        {
            if (combo.SelectedItem is T element) ecrire(element);
        };
    }
}
