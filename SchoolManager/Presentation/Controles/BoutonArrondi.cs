using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SchoolManager.Presentation;

/// <summary>Bouton aux coins arrondis, avec une icône facultative et un effet au survol.</summary>
[DesignerCategory("Code")]
public class BoutonArrondi : Button
{
    private bool _survol, _appuye, _actif;
    private string _icone = "";

    public BoutonArrondi() => Cursor = Cursors.Hand;

    /// <summary>Caractère de la police d'icônes de Windows.</summary>
    [DefaultValue("")]
    public string Icone { get => _icone; set { _icone = value; Invalidate(); } }

    /// <summary>Vrai pour la page du menu actuellement ouverte.</summary>
    [DefaultValue(false)]
    public bool Actif { get => _actif; set { _actif = value; Invalidate(); } }

    protected override void OnMouseEnter(EventArgs e) { _survol = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _survol = _appuye = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _appuye = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _appuye = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var echelle = DeviceDpi / 96f;
        g.Clear(Parent?.BackColor ?? BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var fond = Actif ? Theme.Principale : BackColor;
        if (Enabled && _appuye) fond = Theme.Melanger(fond, Color.Black, 0.18f);
        else if (Enabled && _survol) fond = Theme.Melanger(fond, fond.GetBrightness() > 0.6f ? Color.Black : Color.White, 0.12f);
        var texte = Enabled ? ForeColor : Color.Gray;

        var cadre = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
        Theme.Remplir(g, fond, cadre, 6 * echelle);
        if (Focused && ShowFocusCues)
        {
            // Contour visible quand on se déplace avec la touche Tab.
            using var contour = Theme.Arrondi(RectangleF.Inflate(cadre, -3 * echelle, -3 * echelle), 4 * echelle);
            using var stylo = new Pen(texte, echelle);
            g.DrawPath(stylo, contour);
        }

        var zone = new Rectangle(Padding.Left, 0, Width - Padding.Horizontal, Height);
        const TextFormatFlags milieu = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
        if (Icone != "")
        {
            using var police = new Font(Theme.PoliceIcones, Font.Size + 2);
            if (Text == "")
            {
                TextRenderer.DrawText(g, Icone, police, zone, texte, milieu | TextFormatFlags.HorizontalCenter);
                return;
            }
            TextRenderer.DrawText(g, Icone, police, zone, texte, milieu | TextFormatFlags.Left);
            zone.X += (int)(30 * echelle);
            zone.Width -= (int)(30 * echelle);
        }
        var position = TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
        TextRenderer.DrawText(g, Text, Font, zone, texte, milieu | position | TextFormatFlags.EndEllipsis);
    }
}
