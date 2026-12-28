using System.ComponentModel;

namespace SchoolManager.Presentation;

/// <summary>Menu de gauche, avec le liseré de trois couleurs sur son bord droit.</summary>
[DesignerCategory("Code")]
public class PanneauMenu : Panel
{
    public PanneauMenu()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var largeur = 4 * DeviceDpi / 96f;
        Theme.Lisere(e.Graphics, new RectangleF(Width - largeur, 0, largeur, Height), true);
    }
}
