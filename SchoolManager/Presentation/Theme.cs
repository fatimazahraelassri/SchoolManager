using System.Drawing.Drawing2D;

namespace SchoolManager.Presentation;

/// <summary>Couleurs, icônes et outils de dessin communs à toute l'application.</summary>
public static class Theme
{
    public static readonly Color Principale = Color.FromArgb(15, 118, 110);
    public static readonly Color Foncee = Color.FromArgb(19, 78, 74);
    public static readonly Color Claire = Color.FromArgb(226, 242, 239);
    public static readonly Color Bordure = Color.FromArgb(126, 184, 176);
    public static readonly Color Turquoise = Color.FromArgb(94, 208, 190);
    public static readonly Color Jaune = Color.FromArgb(250, 190, 70);
    public static readonly Color Corail = Color.FromArgb(244, 124, 104);
    public static readonly Color TexteDoux = Color.FromArgb(91, 112, 109);

    /// <summary>Police d'icônes fournie avec Windows 10 et 11.</summary>
    public const string PoliceIcones = "Segoe MDL2 Assets";

    /// <summary>Icône de chaque page du menu.</summary>
    public static string Icone(string page) => page switch
    {
        "Mes classes" => "\uE80F",
        "Étudiants" => "\uE7BE",
        "Enseignants" => "\uE77B",
        "Matières" => "\uE82D",
        "Classes" => "\uE716",
        "Emploi du temps" => "\uE787",
        "Notes" => "\uE70F",
        "Absences" => "\uE823",
        "Statistiques" => "\uE9D2",
        "Utilisateurs" => "\uE8D7",
        _ => ""
    };

    /// <summary>Mélange deux couleurs : 0 donne la première, 1 donne la seconde.</summary>
    public static Color Melanger(Color a, Color b, float part) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * part),
        (int)(a.G + (b.G - a.G) * part),
        (int)(a.B + (b.B - a.B) * part));

    /// <summary>Contour d'un rectangle aux coins arrondis.</summary>
    public static GraphicsPath Arrondi(RectangleF r, float rayon)
    {
        var chemin = new GraphicsPath();
        var d = Math.Min(rayon * 2, Math.Min(r.Width, r.Height));
        if (d <= 0) return chemin;
        chemin.AddArc(r.X, r.Y, d, d, 180, 90);
        chemin.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        chemin.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        chemin.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        chemin.CloseFigure();
        return chemin;
    }

    public static void Remplir(Graphics g, Color couleur, RectangleF r, float rayon)
    {
        using var chemin = Arrondi(r, rayon);
        using var pinceau = new SolidBrush(couleur);
        g.FillPath(pinceau, chemin);
    }

    /// <summary>Signature de l'application : un trait turquoise, jaune et corail.</summary>
    public static void Lisere(Graphics g, RectangleF r, bool vertical)
    {
        var debut = 0f;
        foreach (var (couleur, part) in new[] { (Turquoise, 0.6f), (Jaune, 0.25f), (Corail, 0.15f) })
        {
            using var pinceau = new SolidBrush(couleur);
            g.FillRectangle(pinceau, vertical
                ? new RectangleF(r.X, r.Y + r.Height * debut, r.Width, r.Height * part + 1)
                : new RectangleF(r.X + r.Width * debut, r.Y, r.Width * part + 1, r.Height));
            debut += part;
        }
    }
}
