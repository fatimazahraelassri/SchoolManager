using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SchoolManager.Presentation;

/// <summary>
/// Fond de la page de connexion : une grande carte avec le formulaire à gauche
/// et une illustration à droite. Tout est dessiné par le code et suit la taille de la fenêtre.
/// </summary>
[DesignerCategory("Code")]
public class FondConnexion : Panel
{
    public FondConnexion()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    private float Echelle => DeviceDpi / 96f;

    private RectangleF Zone
    {
        get
        {
            var largeur = Math.Min(Width - 80 * Echelle, 1240 * Echelle);
            var hauteur = Math.Min(Height - 80 * Echelle, 720 * Echelle);
            return new RectangleF((Width - largeur) / 2, (Height - hauteur) / 2, largeur, hauteur);
        }
    }

    /// <summary>Centre le formulaire dans la moitié gauche de la carte.</summary>
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (Controls.Count == 0) return;
        var zone = Zone;
        var formulaire = Controls[0];
        formulaire.Location = new Point(
            (int)(zone.X + zone.Width * 0.245f - formulaire.Width / 2f),
            (int)(zone.Y + (zone.Height - formulaire.Height) / 2));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var zone = Zone;
        if (zone.Width <= 0 || zone.Height <= 0) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // Arrière-plan : grands cercles dans deux coins
        g.Clear(Color.FromArgb(238, 248, 246));
        var cote = Math.Min(Width, Height);
        foreach (var (taille, couleur) in new[]
                 {
                     (1.10f, Color.FromArgb(217, 239, 235)), (0.88f, Color.FromArgb(190, 227, 221)),
                     (0.66f, Color.FromArgb(158, 211, 203))
                 })
        {
            Cercle(g, couleur, cote * 0.08f, cote * 0.10f, cote * taille / 2);
            Cercle(g, couleur, Width - cote * 0.06f, Height - cote * 0.06f, cote * taille / 2);
        }

        // Ombre douce, puis carte
        for (var i = 12; i > 0; i--)
            Theme.Remplir(g, Color.FromArgb(5, 15, 61, 62),
                new RectangleF(zone.X - i * Echelle, zone.Y - (i - 6) * Echelle, zone.Width + 2 * i * Echelle, zone.Height + 2 * i * Echelle),
                (22 + i) * Echelle);
        using var carte = Theme.Arrondi(zone, 22 * Echelle);

        // Partie droite : trois vagues, dessinées à part puis découpées selon la carte (bords lisses)
        using var image = new Bitmap(Width, Height);
        using var vagues = Graphics.FromImage(image);
        vagues.SmoothingMode = SmoothingMode.AntiAlias;
        vagues.Clear(Color.White);
        var rayon = Math.Max(zone.Width * 0.60f, zone.Height * 0.80f);
        var centreX = zone.X + zone.Width * 0.49f + rayon;
        var centreY = zone.Y + zone.Height / 2;
        Cercle(vagues, Color.FromArgb(200, 234, 228), centreX, centreY, rayon);
        Cercle(vagues, Color.FromArgb(120, 194, 184), centreX, centreY, rayon - zone.Width * 0.035f);
        var interieur = rayon - zone.Width * 0.07f;
        using (var degrade = new LinearGradientBrush(zone, Color.FromArgb(20, 140, 130), Color.FromArgb(15, 84, 84), 60f))
            vagues.FillEllipse(degrade, centreX - interieur, centreY - interieur, 2 * interieur, 2 * interieur);
        using (var texture = new TextureBrush(image)) g.FillPath(texture, carte);

        DessinerIllustration(g, new RectangleF(zone.X + zone.Width * 0.59f, zone.Y, zone.Width * 0.38f, zone.Height));
    }

    private static void Cercle(Graphics g, Color couleur, float x, float y, float rayon)
    {
        using var pinceau = new SolidBrush(couleur);
        g.FillEllipse(pinceau, x - rayon, y - rayon, 2 * rayon, 2 * rayon);
    }

    /// <summary>Ordinateur, livres, plante et toque de diplômé, dessinés dans un repère de 400 x 380.</summary>
    private static void DessinerIllustration(Graphics g, RectangleF zone)
    {
        var echelle = Math.Min(zone.Width / 400, zone.Height / 440);
        var etat = g.Save();
        g.TranslateTransform(zone.X + (zone.Width - 400 * echelle) / 2, zone.Y + (zone.Height - 380 * echelle) / 2);
        g.ScaleTransform(echelle, echelle);

        Color nuit = Color.FromArgb(10, 50, 52), menthe = Color.FromArgb(94, 208, 190),
            jaune = Color.FromArgb(250, 200, 90), corail = Color.FromArgb(244, 124, 104),
            gris = Color.FromArgb(222, 235, 233), vert = Color.FromArgb(20, 140, 130);
        void Bloc(Color c, float x, float y, float l, float h, float r = 0) => Theme.Remplir(g, c, new RectangleF(x, y, l, h), r <= 0 ? 0.5f : r);
        void Forme(Color c, params PointF[] points) { using var p = new SolidBrush(c); g.FillPolygon(p, points); }

        // Cercle clair derrière l'ordinateur et table
        Cercle(g, Color.FromArgb(28, 255, 255, 255), 200, 140, 138);
        Bloc(Color.FromArgb(70, 5, 35, 38), 14, 262, 372, 8, 4);

        // Ordinateur : écran, tableau de bord, clavier
        Bloc(nuit, 82, 82, 236, 162, 10);
        Bloc(Color.White, 91, 91, 218, 144, 4);
        Bloc(vert, 91, 91, 42, 144, 4);
        Cercle(g, Color.White, 112, 109, 8);
        for (var i = 0; i < 4; i++) Bloc(Color.FromArgb(120, 255, 255, 255), 100, 130 + i * 16, 24, 5, 2.5f);
        Bloc(nuit, 146, 102, 72, 7, 3.5f);
        Bloc(gris, 146, 115, 110, 5, 2.5f);
        float[] barres = [26, 44, 34, 58, 48];
        for (var i = 0; i < barres.Length; i++)
            Bloc(i == 3 ? jaune : menthe, 148 + i * 17, 222 - barres[i], 11, barres[i], 2);
        for (var i = 0; i < 4; i++)
        {
            Cercle(g, i == 1 ? corail : vert, 250, 140 + i * 24, 6);
            Bloc(gris, 262, 135 + i * 24, 36, 4, 2);
            Bloc(gris, 262, 142 + i * 24, 24, 4, 2);
        }
        Forme(gris, new(66, 246), new(334, 246), new(350, 260), new(50, 260));
        Bloc(Color.FromArgb(180, 202, 199), 50, 258, 300, 5, 2.5f);
        Bloc(Color.FromArgb(180, 202, 199), 172, 246, 56, 5, 2);

        // Toque de diplômé posée sur l'écran
        Forme(Color.FromArgb(16, 72, 74), new(232, 58), new(232, 80), new(262, 90), new(292, 80), new(292, 58));
        Forme(nuit, new(206, 52), new(262, 30), new(318, 52), new(262, 74));
        using (var cordon = new Pen(jaune, 2.5f)) g.DrawLines(cordon, [new PointF(262, 52), new(306, 60), new(306, 82)]);
        Bloc(jaune, 302, 80, 8, 14, 2);

        // Livres
        Bloc(corail, 10, 246, 56, 16, 3); Bloc(Color.White, 20, 250, 42, 8, 1);
        Bloc(jaune, 16, 230, 48, 16, 3); Bloc(Color.White, 26, 234, 34, 8, 1);
        Bloc(menthe, 12, 214, 50, 16, 3); Bloc(Color.White, 22, 218, 36, 8, 1);

        // Plante
        void Feuille(Color c, float angle, float longueur)
        {
            var sauvegarde = g.Save();
            g.TranslateTransform(364, 226);
            g.RotateTransform(angle);
            using var chemin = new GraphicsPath();
            chemin.AddBezier(0, 0, -14, -longueur * 0.4f, -8, -longueur * 0.8f, 0, -longueur);
            chemin.AddBezier(0, -longueur, 8, -longueur * 0.8f, 14, -longueur * 0.4f, 0, 0);
            using var pinceau = new SolidBrush(c);
            g.FillPath(pinceau, chemin);
            g.Restore(sauvegarde);
        }
        Feuille(Color.FromArgb(60, 176, 158), -34, 52); Feuille(Color.FromArgb(60, 176, 158), 30, 50);
        Feuille(menthe, -12, 70); Feuille(menthe, 11, 62);
        Forme(Color.White, new(344, 224), new(386, 224), new(380, 262), new(350, 262));
        Forme(gris, new(344, 224), new(386, 224), new(385, 231), new(345, 231));

        // Texte
        using var centre = new StringFormat { Alignment = StringAlignment.Center };
        using var grand = new Font("Segoe UI", 21, FontStyle.Bold, GraphicsUnit.Pixel);
        using var petit = new Font("Segoe UI", 14, GraphicsUnit.Pixel);
        using var doux = new SolidBrush(Color.FromArgb(214, 240, 236));
        g.DrawString("Toute votre école au même endroit", grand, Brushes.White, new RectangleF(-10, 296, 420, 32), centre);
        g.DrawString("Étudiants, notes, absences et emplois du temps", petit, doux, new RectangleF(0, 332, 400, 26), centre);
        g.Restore(etat);
    }
}
