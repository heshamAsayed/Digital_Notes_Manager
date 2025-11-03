using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Digital_Notes_Manager.Utilities
{
    public class ModernProfilePanel : Panel
    {
        private Bitmap _currentImage;
        private float _currentScale = 1.0f;
        private bool _isHovered = false;
        private bool _isPressed = false;
        private System.Windows.Forms.Timer _animationTimer;

        private const float HoverScale = 1.18f;
        private const float PressedScale = 0.95f;
        private const int AnimationInterval = 16;

        public event EventHandler ProfileClicked;

        public string ImagePath { get; set; }
        public Image DefaultImage { get; set; } = Properties.Resources.default_user;

        public ModernProfilePanel()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(60, 60);
            this.Cursor = Cursors.Hand;

            InitializeAnimationTimer();
            SetupMouseEvents();

            this.Paint += ModernProfilePanel_Paint;
        }

        private void InitializeAnimationTimer()
        {
            //_animationTimer = new System.Windows.Forms.Timer { Interval = AnimationInterval };
            _animationTimer.Tick += (s, e) =>
            {
                float target = _isPressed ? PressedScale : (_isHovered ? HoverScale : 1.0f);

                if (Math.Abs(_currentScale - target) < 0.01f)
                {
                    _currentScale = target;
                    _animationTimer.Stop();
                }
                else
                {
                    _currentScale += _currentScale < target ? 0.04f : -0.04f;
                }

                this.Invalidate();
            };
        }

        private void SetupMouseEvents()
        {
            this.MouseEnter += (s, e) => { _isHovered = true; _animationTimer.Start(); };
            this.MouseLeave += (s, e) => { _isHovered = false; _isPressed = false; _animationTimer.Start(); };
            this.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { _isPressed = true; _animationTimer.Start(); } };
            this.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && _isPressed)
                {
                    _isPressed = false;
                    _animationTimer.Start();
                    ProfileClicked?.Invoke(this, EventArgs.Empty);
                }
            };
        }

        public void UpdateImage(string newPath)
        {
            ImagePath = newPath;
            _currentScale = 0.7f; // ابدأ من صغير
            _animationTimer.Start();
        }

        private void ModernProfilePanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            int w = this.Width;
            int h = this.Height;
            int size = Math.Min(w, h) - 12;
            int x = (w - size) / 2;
            int y = (h - size) / 2;

            int scaledSize = (int)(size * _currentScale);
            int offsetX = (w - scaledSize) / 2;
            int offsetY = (h - scaledSize) / 2;

            // 1. ظل خارجي
            using (var shadowPath = new GraphicsPath())
            {
                shadowPath.AddEllipse(offsetX + 5, offsetY + 5, scaledSize, scaledSize);
                using (var shadowBrush = new PathGradientBrush(shadowPath))
                {
                    shadowBrush.CenterColor = Color.FromArgb(90, 0, 0, 0);
                    shadowBrush.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(shadowBrush, shadowPath);
                }
            }

            // 2. تحميل الصورة
            if (_currentImage == null || _currentImage.Tag?.ToString() != ImagePath)
            {
                _currentImage?.Dispose();
                _currentImage = LoadUserImage();
                _currentImage.Tag = ImagePath;
            }

            // 3. رسم الصورة دائرية
            using (var clipPath = new GraphicsPath())
            {
                clipPath.AddEllipse(offsetX, offsetY, scaledSize, scaledSize);
                g.SetClip(clipPath);
                g.DrawImage(_currentImage, offsetX, offsetY, scaledSize, scaledSize);
                g.ResetClip();
            }

            // 4. حدود بيضاء
            using (var pen = new Pen(Color.White, 3.5f))
            {
                g.DrawEllipse(pen, offsetX, offsetY, scaledSize, scaledSize);
            }

            // 5. توهج عند Hover
            if (_isHovered && !_isPressed)
            {
                using (var glowPen = new Pen(Color.FromArgb(120, 100, 180, 255), 7))
                {
                    g.DrawEllipse(glowPen, offsetX - 4, offsetY - 4, scaledSize + 8, scaledSize + 8);
                }
            }

            // 6. أيقونة كاميرا صغيرة في الأسفل (اختياري)
            if (_isHovered)
            {
                string cam = "Camera";
                var font = new Font("Segoe UI Emoji", 10f, FontStyle.Regular);
                var textSize = g.MeasureString(cam, font);
                var textX = (w - textSize.Width) / 2;
                var textY = h - 20;

                using (var brush = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
                {
                    g.DrawString(cam, font, brush, textX, textY);
                }
            }
        }

        private Bitmap LoadUserImage()
        {
            if (!string.IsNullOrEmpty(ImagePath) && File.Exists(ImagePath))
            {
                try
                {
                    var img = new Bitmap(ImagePath);
                    FixImageOrientation(img);
                    return img;
                }
                catch { /* ignore */ }
            }
            return new Bitmap(DefaultImage);
        }

        private void FixImageOrientation(Bitmap img)
        {
            const int ExifOrientationId = 0x0112;
            if (!img.PropertyIdList.Contains(ExifOrientationId)) return;

            var prop = img.GetPropertyItem(ExifOrientationId);
            int val = BitConverter.ToUInt16(prop.Value, 0);
            var rot = RotateFlipType.RotateNoneFlipNone;

            if (val == 3 || val == 4) rot = RotateFlipType.Rotate180FlipNone;
            else if (val == 5 || val == 6) rot = RotateFlipType.Rotate90FlipNone;
            else if (val == 7 || val == 8) rot = RotateFlipType.Rotate270FlipNone;

            if (val == 2 || val == 4 || val == 5 || val == 7) rot |= RotateFlipType.RotateNoneFlipX;

            if (rot != RotateFlipType.RotateNoneFlipNone)
            {
                img.RotateFlip(rot);
                img.RemovePropertyItem(ExifOrientationId);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _currentImage?.Dispose();
                _animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}