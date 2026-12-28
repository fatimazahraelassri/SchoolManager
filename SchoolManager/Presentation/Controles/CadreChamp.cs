using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SchoolManager.Presentation;

/// <summary>Cadre arrondi avec une icône autour d'un champ ; il se colore quand le champ est actif.</summary>
[DesignerCategory("Code")]
public class CadreChamp : Panel
{
    private string _icone = "";

    public CadreChamp()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Cursor = Cursors.IBeam;
    }

    [DefaultValue("")]
    public string Icone { get => _icone; set { _icone = value; Invalidate(); } }

    protected override void OnEnter(EventArgs e) { base.OnEnter(e); Invalidate(); }
    protected override void OnLeave(EventArgs e) { base.OnLeave(e); Invalidate(); }

    /// <summary>Un clic n'importe où dans le cadre place le curseur dans le champ.</summary>
    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Controls.OfType<TextBox>().FirstOrDefault()?.Focus();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var echelle = DeviceDpi / 96f;
        var couleur = ContainsFocus ? Theme.Principale : Theme.Bordure;
        g.Clear(Parent?.BackColor ?? BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var cadre = RectangleF.Inflate(new RectangleF(0, 0, Width, Height), -echelle, -echelle);
        Theme.Remplir(g, BackColor, cadre, 8 * echelle);
        using var contour = Theme.Arrondi(cadre, 8 * echelle);
        using var stylo = new Pen(couleur, (ContainsFocus ? 2f : 1.2f) * echelle);
        g.DrawPath(stylo, contour);

        using var police = new Font(Theme.PoliceIcones, 11F);
        TextRenderer.DrawText(g, Icone, police, new Rectangle(0, 0, (int)(42 * echelle), Height),
            ContainsFocus ? Theme.Principale : Theme.TexteDoux,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
