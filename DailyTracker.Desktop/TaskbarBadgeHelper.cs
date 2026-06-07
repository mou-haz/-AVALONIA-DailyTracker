using System;
using System.Drawing;
using System.Threading.Tasks;
using DailyTracker.Base.Application.Services.Notification;
using DailyTracker.Base.Application.Services.Notification.BadgeNotifications;

namespace DailyTracker.Desktop;

public static class TaskbarBadgeHelper
{
    public static ValueTask HandleBadgeNotification(BadgeNotification notification)
    {
        (IntPtr iconHandle, string accessText) = !string.IsNullOrWhiteSpace(notification.Content)
            ? (GetTaskbarBadge(notification.Content, notification.Severity), notification.Content)
            : (IntPtr.Zero, string.Empty);

        TaskbarOverlay.Instance.SetOverlayIcon(iconHandle, accessText);
        return ValueTask.CompletedTask;
    }

    private static nint GetTaskbarBadge(string text, NotificationSeverity severity)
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

            g.FillEllipse(severity switch
            {
                NotificationSeverity.Success => Brushes.Green,
                NotificationSeverity.Information => Brushes.Turquoise,
                NotificationSeverity.Error => Brushes.Red,
                NotificationSeverity.Warning => Brushes.Yellow,
                _ => Brushes.Aqua,
            }, 0, 0, size, size);

            // Draw the text centered within the ellipse
            //using (Font font = new Font(new FontFamily("Arial"), size * 0.85f / text.Length, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var font = new Font(new FontFamily("Segoe UI"), size * 0.75f / text.Length, System.Drawing.FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush textBrush = new SolidBrush(Color.Black))
            {
                g.DrawString(text, font, textBrush, rectF, new StringFormat()
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                });
            }

            return bitmap.GetHicon();
            // using (var ms = new MemoryStream())
            // {
            //     bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            //     return Icon.FromHandle(new Bitmap(ms).GetHicon());
            // }
        }
    }
}