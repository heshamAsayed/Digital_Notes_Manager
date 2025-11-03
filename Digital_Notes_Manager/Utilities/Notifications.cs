using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Notes_Manager.Utilities
{
    public static class Notifications
    {
        public static async void Notify(string message, Form _form, NotificationType type = NotificationType.Info)
        {
            // Create notification panel with double buffering
            Panel notificationPanel = new DoubleBufferedPanel
            {
                AutoSize = false,
                MaximumSize = new Size(500, 0),
                MinimumSize = new Size(250, 60),
                Padding = new Padding(20, 15, 20, 15),
                BackColor = Color.Transparent
            };

            // Create message label with word wrap
            Label msgLabel = new Label
            {
                Text = message,
                AutoSize = true,
                MaximumSize = new Size(460, 0), // للـ word wrap
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            notificationPanel.Controls.Add(msgLabel);

            // حساب الحجم المناسب
            msgLabel.Location = new Point(20, 15);
            notificationPanel.Size = new Size(
                msgLabel.Width + 40,
                msgLabel.Height + 30
            );

            // وضعها في منتصف الشاشة (Screen وليس Form)
            Screen currentScreen = Screen.FromControl(_form);
            Point screenCenter = new Point(
                currentScreen.WorkingArea.Left + (currentScreen.WorkingArea.Width - notificationPanel.Width) / 2,
                currentScreen.WorkingArea.Top + (currentScreen.WorkingArea.Height - notificationPanel.Height) / 2
            );

            // تحويل إلى إحداثيات الـ Form
            notificationPanel.Location = _form.PointToClient(screenCenter);

            Color notificationColor = GetNotificationColor(type);

            // Custom paint for rounded corners and gradient
            notificationPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(0, 0, notificationPanel.Width - 1, notificationPanel.Height - 1);

                // Background with gradient
                using (var path = GetRoundedRect(rect, 12))
                {
                    // Gradient background - أكثر شفافية
                    using (var lgb = new LinearGradientBrush(
                        rect,
                        Color.FromArgb(170, notificationColor),
                        Color.FromArgb(150, ControlPaint.Dark(notificationColor, 0.1f)),
                        LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillPath(lgb, path);
                    }

                    // Outer glow/shadow
                    using (var shadowPath = GetRoundedRect(
                        new Rectangle(2, 2, rect.Width - 4, rect.Height - 4), 12))
                    {
                        using (var shadowPen = new Pen(Color.FromArgb(60, 0, 0, 0), 3))
                        {
                            e.Graphics.DrawPath(shadowPen, shadowPath);
                        }
                    }

                    // Border
                    using (var borderPen = new Pen(Color.FromArgb(100, 255, 255, 255), 1.5f))
                    {
                        e.Graphics.DrawPath(borderPen, path);
                    }

                    // Inner highlight
                    using (var innerPath = GetRoundedRect(
                        new Rectangle(1, 1, rect.Width - 3, rect.Height - 3), 11))
                    {
                        using (var highlightPen = new Pen(Color.FromArgb(40, 255, 255, 255), 1))
                        {
                            e.Graphics.DrawPath(highlightPen, innerPath);
                        }
                    }
                }
            };

            _form.Controls.Add(notificationPanel);
            notificationPanel.BringToFront();
            notificationPanel.Visible = true;

            // انتظار 3 ثواني
            await Task.Delay(3000);

            _form.Controls.Remove(notificationPanel);
            notificationPanel.Dispose();
        }

        // Custom Panel with DoubleBuffering enabled
        private class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                this.DoubleBuffered = true;
                this.SetStyle(ControlStyles.UserPaint |
                             ControlStyles.AllPaintingInWmPaint |
                             ControlStyles.OptimizedDoubleBuffer, true);
                this.UpdateStyles();
            }
        }

        private static GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Color GetNotificationColor(NotificationType type)
        {
            switch (type)
            {
                case NotificationType.Success:
                    return Color.FromArgb(46, 204, 113); // Green
                case NotificationType.Error:
                    return Color.FromArgb(231, 76, 60); // Red
                case NotificationType.Warning:
                    return Color.FromArgb(241, 196, 15); // Yellow/Orange
                case NotificationType.Info:
                default:
                    return Color.FromArgb(52, 152, 219); // Blue
            }
        }

        // Overload للاستخدام القديم (backward compatibility)
        public static async void Notfy(string message, Form _form)
        {
            await Task.Run(() => Notify(message, _form));
        }
    }

    public enum NotificationType
    {
        Info,
        Success,
        Error,
        Warning
    }
}