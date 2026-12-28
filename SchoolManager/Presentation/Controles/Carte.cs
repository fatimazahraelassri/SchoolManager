using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SchoolManager.Presentation;

/// <summary>Carte blanche des formulaires : coins arrondis, bordure et liseré de trois couleurs en haut.</summary>
[DesignerCategory("Code")]
public class Carte : PanneauChamps
{
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        var echelle = DeviceDpi / 96f;
        g.Clear(Parent?.BackColor ?? BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var cadre = RectangleF.Inflate(new RectangleF(PointF.Empty, ClientSize), -echelle, -echelle);
        Theme.Remplir(g, BackColor, cadre, 12 * echelle);
        using var contour = Theme.Arrondi(cadre, 12 * echelle);

        var etat = g.Save();
        g.SetClip(contour, CombineMode.Intersect);
        Theme.Lisere(g, new RectangleF(cadre.X, cadre.Y, cadre.Width, 5 * echelle), false);
        g.Restore(etat);

        using var stylo = new Pen(Theme.Bordure, 1.6f * echelle);
        g.DrawPath(stylo, contour);
    }
}
