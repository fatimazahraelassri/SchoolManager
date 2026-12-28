using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SchoolManager.Presentation;

/// <summary>Tableau entouré d'une bordure visible aux coins arrondis.</summary>
[DesignerCategory("Code")]
public class Grille : DataGridView
{
    public Grille() => DoubleBuffered = true;

    protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(); }
    protected override void OnScroll(ScrollEventArgs e) { base.OnScroll(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        var echelle = DeviceDpi / 96f;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var cadre = RectangleF.Inflate(new RectangleF(0, 0, Width, Height), -echelle, -echelle);
        using var contour = Theme.Arrondi(cadre, 10 * echelle);

        // Les quatre coins prennent la couleur du fond de l'écran.
        using var coins = new GraphicsPath(FillMode.Alternate);
        coins.AddRectangle(new RectangleF(-1, -1, Width + 2, Height + 2));
        coins.AddPath(contour, false);
        using var fond = new SolidBrush(Parent?.BackColor ?? BackgroundColor);
        g.FillPath(fond, coins);

        using var stylo = new Pen(Theme.Bordure, 1.6f * echelle);
        g.DrawPath(stylo, contour);
    }
}
