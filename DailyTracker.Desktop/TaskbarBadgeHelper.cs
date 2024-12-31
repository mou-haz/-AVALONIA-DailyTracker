using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using DailyTracker.Base.Application.Services.NotificationService;

namespace DailyTracker.Desktop;

public static class TaskbarBadgeHelper
{
    public static ValueTask HandleBadgeNotification(BadgeNotification notification)
    {
        if (!string.IsNullOrWhiteSpace(notification.Content))
        {
            IntPtr overlayIcon = GetTaskbarBadge(notification.Content, notification.Severity);
            TaskbarOverlay.Instance.SetOverlayIcon(Process.GetCurrentProcess().MainWindowHandle, overlayIcon,
                notification.Content);
        }
        else
        {
            TaskbarOverlay.Instance.SetOverlayIcon(Process.GetCurrentProcess().MainWindowHandle, IntPtr.Zero,
                string.Empty);
        }

        return ValueTask.CompletedTask;
    }

    private static IntPtr GetTaskbarBadge(string text, NotificationSeverity severity)
    {
        const int size = 64;

        RectangleF rectF = new(0, 0, size, size);
        using (Bitmap bitmap = new(size, size))
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.Transparent);

            // Set high-quality rendering options
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            // Draw the ellipse with the specified severity color
            using (System.Drawing.Brush ellipseBrush = severity switch
                   {
                       NotificationSeverity.Success => System.Drawing.Brushes.Green,
                       NotificationSeverity.Information => System.Drawing.Brushes.Turquoise,
                       NotificationSeverity.Error => System.Drawing.Brushes.Red,
                       NotificationSeverity.Warning => System.Drawing.Brushes.Yellow,
                       _ => System.Drawing.Brushes.Aqua,
                   })
            {
                g.FillEllipse(ellipseBrush, 0, 0, size, size);
            }

            // Draw the text centered within the ellipse
            using (Font font = new Font(new FontFamily("Arial"), size * 0.7f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Brush textBrush = new SolidBrush(Color.Black))
            {
                g.DrawString(text, font, textBrush, rectF, new StringFormat()
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                });
            }

            return bitmap.GetHicon();
        }
    }
}