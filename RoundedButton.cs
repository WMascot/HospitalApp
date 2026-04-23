using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HospitalApp;

public class RoundedButton : Button
{
    private int cornerRadius = 15;

    public int CornerRadius
    {
        get { return cornerRadius; }
        set
        {
            cornerRadius = value;
            Invalidate(); // Перерисовать кнопку при изменении радиуса
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        // Включаем сглаживание
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // Создаем скругленную форму кнопки
        using (var path = new GraphicsPath())
        {
            path.AddRoundedRectangle(new Rectangle(0, 0, Width, Height), cornerRadius);
            Region = new Region(path);

            // Заливка фона кнопки
            using (var brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            // Рисуем границу
            using (var pen = new Pen(ForeColor, 1.7f))
            {
                pen.Alignment = PenAlignment.Inset;
                e.Graphics.DrawPath(pen, path);
            }

            // Рисуем текст
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

public static class GraphicsPathExtensions
{
    public static void AddRoundedRectangle(this GraphicsPath path, Rectangle rect, int radius)
    {
        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return;
        }

        int diameter = radius * 2;
        Size size = new Size(diameter, diameter);
        Rectangle arc = new Rectangle(rect.Location, size);

        // Верхний левый угол
        path.AddArc(arc, 180, 90);

        // Верхний правый угол
        arc.X = rect.Right - diameter;
        path.AddArc(arc, 270, 90);

        // Нижний правый угол
        arc.Y = rect.Bottom - diameter;
        path.AddArc(arc, 0, 90);

        // Нижний левый угол
        arc.X = rect.Left;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
    }
}