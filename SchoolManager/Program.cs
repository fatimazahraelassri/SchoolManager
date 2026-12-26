using System.Globalization;

namespace SchoolManager
{
    internal static class Program
    {
        /// <summary>Point d'entrée de l'application.</summary>
        [STAThread]
        static void Main()
        {
            // Dates et nombres au format français
            var culture = CultureInfo.GetCultureInfo("fr-FR");
            CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.CurrentUICulture = CultureInfo.DefaultThreadCurrentUICulture = culture;

            ApplicationConfiguration.Initialize();
            try
            {
                var chemin = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                Application.Run(new Form1(Assemblage.Creer(MySqlConnectionFactory.DepuisFichier(chemin))));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "SchoolManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
