using SchoolManager.Presentation;

namespace SchoolManager
{
    /// <summary>Fenêtre principale : le menu à gauche, l'écran courant à droite, le message en bas.</summary>
    public partial class Form1 : Form
    {
        private readonly MainViewModel? _vm;
        private ViewModelBase? _ecran;

        /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
        public Form1() => InitializeComponent();

        public Form1(MainViewModel vm) : this()
        {
            _vm = vm;
            boutonDeconnecter.Lier(vm.DeconnecterCommand);
            vm.Menu.ListChanged += (_, _) => AfficherMenu();
            vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(vm.VueCourante)) AfficherEcran();
                if (e.PropertyName == nameof(vm.EstConnecte)) AfficherMenu();
                if (e.PropertyName == nameof(vm.PageCourante)) MarquerPage();
            };
            AfficherMenu();
            AfficherEcran();
        }

        /// <summary>Associe chaque ViewModel à son écran.</summary>
        private static Control CreerVue(ViewModelBase ecran) => ecran switch
        {
            LoginViewModel vm => new LoginView(vm),
            EtudiantViewModel vm => new EtudiantView(vm),
            NoteViewModel vm => new NoteView(vm),
            StatistiqueViewModel vm => new StatistiqueView(vm),
            EnseignantViewModel vm => new EnseignantView(vm),
            MatiereViewModel vm => new MatiereView(vm),
            UtilisateurViewModel vm => new UtilisateurView(vm),
            EmploiDuTempsViewModel vm => new EmploiDuTempsView(vm),
            MesClassesViewModel vm => new MesClassesView(vm),
            ClasseViewModel vm => new ClasseView(vm),
            AbsenceViewModel vm => new AbsenceView(vm),
            _ => throw new InvalidOperationException("Écran inconnu : " + ecran.GetType().Name)
        };

        private void AfficherEcran()
        {
            if (_ecran is not null) _ecran.PropertyChanged -= Ecran_PropertyChanged;
            _ecran = _vm!.VueCourante;
            _ecran.PropertyChanged += Ecran_PropertyChanged;

            AcceptButton = null;
            var ancienne = panneauContenu.Controls.Cast<Control>().FirstOrDefault();
            var vue = CreerVue(_ecran);
            vue.Dock = DockStyle.Fill;
            panneauContenu.Controls.Clear();
            panneauContenu.Controls.Add(vue);
            ancienne?.Dispose();
            AfficherMessage();
        }

        private void Ecran_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(ViewModelBase.Message) or nameof(ViewModelBase.EstErreur)) AfficherMessage();
        }

        private void AfficherMessage()
        {
            etiquetteMessage.Text = _ecran!.Message;
            etiquetteMessage.ForeColor = _ecran.EstErreur ? Color.Firebrick : Color.SeaGreen;
        }

        private void AfficherMenu()
        {
            panneauMenu.Visible = _vm!.EstConnecte;

            // La page de connexion occupe toute la fenêtre et affiche elle-même ses messages.
            etiquetteMessage.Visible = _vm.EstConnecte;
            var marge = _vm.EstConnecte ? LogicalToDeviceUnits(20) : 0;
            panneauContenu.Padding = new Padding(marge, marge * 3 / 4, marge, 0);
            etiquetteUtilisateur.Text = _vm.NomUtilisateur;

            foreach (var bouton in listeMenu.Controls.Cast<Control>().ToList()) bouton.Dispose();
            foreach (var page in _vm.Menu)
            {
                var bouton = new BoutonArrondi
                {
                    Text = page.Titre,
                    Icone = Theme.Icone(page.Titre),
                    Size = new Size(listeMenu.ClientSize.Width, boutonDeconnecter.Height),
                    Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(4)),
                    Padding = boutonDeconnecter.Padding,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleLeft,
                    CommandParameter = page,
                    Command = _vm.NaviguerCommand
                };
                bouton.FlatAppearance.BorderSize = 0;
                listeMenu.Controls.Add(bouton);
            }
            MarquerPage();
        }

        /// <summary>Met en évidence la page ouverte dans le menu.</summary>
        private void MarquerPage()
        {
            foreach (var bouton in listeMenu.Controls.OfType<BoutonArrondi>())
                bouton.Actif = bouton.CommandParameter == _vm!.PageCourante;
        }
    }
}
