using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SchoolManager.Presentation;

/// <summary>
/// Panneau qui dessine un cadre arrondi autour de chacun de ses champs de saisie.
/// Le trait coloré à gauche passe du turquoise au jaune quand le champ est actif.
/// </summary>
[DesignerCategory("Code")]
public class PanneauChamps : Panel
{
    private const int HauteurCadre = 32;

    public PanneauChamps()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    private static bool EstChamp(Control c) => c is TextBox or ComboBox or DateTimePicker;

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control is not { } champ || !EstChamp(champ)) return;
        champ.Enter += (_, _) => Invalidate();
        champ.Leave += (_, _) => Invalidate();
        champ.EnabledChanged += (_, _) => Invalidate();
        champ.Move += (_, _) => Invalidate();
        champ.Resize += (_, _) => { CacherBordure(champ); Invalidate(); };
        CacherBordure(champ);
    }

    /// <summary>Les listes et les dates ont une bordure Windows : on la cache sous notre cadre.</summary>
    private static void CacherBordure(Control champ)
    {
        if (champ is TextBox) return;
        var ancienne = champ.Region;
        champ.Region = new Region(new Rectangle(2, 2, champ.Width - 4, champ.Height - 4));
        ancienne?.Dispose();
    }

    protected override void OnScroll(ScrollEventArgs se) { base.OnScroll(se); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        var echelle = DeviceDpi / 96f;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (var champ in Controls.Cast<Control>().Where(c => c.Visible && EstChamp(c)))
        {
            var marge = (champ is TextBox ? 13 : 9) * echelle;
            var hauteur = HauteurCadre * echelle;
            var cadre = new RectangleF(champ.Left - marge, champ.Top + (champ.Height - hauteur) / 2,
                champ.Width + marge + (champ is TextBox ? 9 : 3) * echelle, hauteur);

            var actif = champ.ContainsFocus;
            Theme.Remplir(g, champ.Enabled ? Color.White : SystemColors.Control, cadre, 7 * echelle);

            using var contour = Theme.Arrondi(cadre, 7 * echelle);
            var etat = g.Save();
            g.SetClip(new RectangleF(cadre.X, cadre.Y, 5 * echelle, cadre.Height), CombineMode.Intersect);
            using (var trait = new SolidBrush(!champ.Enabled ? Color.Silver : actif ? Theme.Jaune : Theme.Turquoise))
                g.FillPath(trait, contour);
            g.Restore(etat);

            using var stylo = new Pen(!champ.Enabled ? Color.Silver : actif ? Theme.Principale : Theme.Bordure,
                (actif ? 2f : 1.4f) * echelle);
            g.DrawPath(stylo, contour);
        }
    }
}
