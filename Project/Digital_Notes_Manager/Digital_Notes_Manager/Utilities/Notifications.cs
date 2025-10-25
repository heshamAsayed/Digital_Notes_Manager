using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digital_Notes_Manager.Utilities
{
    public static class Notifications
    {
        public static async void Notfy(string message, Form _form)
        {
            ///      This is Notification For NotifyIcon in Windows Form Application
            //NotifyIcon notifyIcon = new NotifyIcon();
            //notifyIcon.Icon = SystemIcons.Information;
            //notifyIcon.BalloonTipTitle = "Registration Status";
            //notifyIcon.BalloonTipText = message;
            //notifyIcon.Visible = true;
            //notifyIcon.ShowBalloonTip(3000);
            //// Dispose the NotifyIcon after showing the balloon tip
            //Task.Delay(4000).ContinueWith(t => notifyIcon.Dispose());

            Label msgLabel = new Label();
            msgLabel.Text = message;
            msgLabel.AutoSize = true;
            //msgLabel.BackColor = Color.FromArgb(40, 40, 40); 
            msgLabel.BackColor = Color.FromArgb(150, 0, 0, 0); // أسود شبه شفاف
            msgLabel.ForeColor = Color.White;
            msgLabel.Font = new System.Drawing.Font("Segoe UI", 11, FontStyle.Bold);
            msgLabel.Padding = new Padding(15, 8, 15, 8);
            msgLabel.BorderStyle = BorderStyle.FixedSingle;
            //msgLabel.

            // وضعها في منتصف الفورم
            msgLabel.Location = new Point(
                (_form.ClientSize.Width - msgLabel.PreferredWidth) / 2,
                (_form.ClientSize.Height - msgLabel.PreferredHeight) / 2
            );


            _form.Controls.Add(msgLabel);
            msgLabel.BringToFront();

            await Task.Delay(2000);

        
            _form.Controls.Remove(msgLabel);
            msgLabel.Dispose();

        }


    }
}
