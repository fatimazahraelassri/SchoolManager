using System.Windows.Input;

namespace SchoolManager.Presentation;

/// <summary>Relie un bouton (propriété Button.Command) à une méthode du ViewModel.</summary>
public class RelayCommand(Func<object?, Task> executer, Func<bool>? peutExecuter = null) : ICommand
{
    private bool _enCours;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parametre) => peutExecuter?.Invoke() ?? true;

    /// <summary>Demande au bouton de vérifier s'il doit être actif.</summary>
    public void Actualiser() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    public async void Execute(object? parametre)
    {
        // Un double clic n'enregistre pas deux fois.
        if (_enCours || !CanExecute(parametre)) return;
        _enCours = true;
        try
        {
            await executer(parametre);
        }
        finally
        {
            _enCours = false;
        }
    }
}
