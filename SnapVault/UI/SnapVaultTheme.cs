namespace SnapVault.UI
{
    public static class SnapVaultTheme
    {
        public static Color Background => Color.FromArgb(255, 10, 12, 22);
        public static Color Surface => Color.FromArgb(255, 18, 22, 38);
        public static Color SurfaceAlt => Color.FromArgb(255, 25, 30, 55);
        public static Color Accent => Color.FromArgb(255, 0, 200, 255);
        public static Color AccentSecondary => Color.FromArgb(255, 130, 0, 255);
        public static Color TextPrimary => Color.FromArgb(255, 220, 230, 255);
        public static Color TextSecondary => Color.FromArgb(255, 120, 140, 190);
        public static Color Success => Color.FromArgb(255, 0, 220, 130);
        public static Color Danger => Color.FromArgb(255, 255, 60, 80);
        public static Color Border => Color.FromArgb(255, 40, 50, 90);

        public static Font FontTitle => new Font("Segoe UI", 16, FontStyle.Bold, GraphicsUnit.Pixel);
        public static Font FontBody => new Font("Segoe UI", 13, FontStyle.Regular, GraphicsUnit.Pixel);
        public static Font FontSmall => new Font("Segoe UI", 11, FontStyle.Regular, GraphicsUnit.Pixel);
        public static Font FontMono => new Font("Consolas", 12, FontStyle.Regular, GraphicsUnit.Pixel);

        public static void ApplyToForm(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = TextPrimary;
            form.Font = FontBody;
        }

        public static Button CreateButton(string text, Color? accent = null)
        {
            Color color = accent ?? Accent;
            Button btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, color.R, color.G, color.B),
                ForeColor = color,
                Font = new Font("Segoe UI", 12, FontStyle.Bold, GraphicsUnit.Pixel),
                Cursor = Cursors.Hand,
                Height = 38
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(150, color.R, color.G, color.B);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, color.R, color.G, color.B);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(120, color.R, color.G, color.B);
            return btn;
        }

        public static Label CreateLabel(string text, bool title = false)
        {
            return new Label
            {
                Text = text,
                ForeColor = title ? TextPrimary : TextSecondary,
                Font = title ? FontTitle : FontBody,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        public static Panel CreateSeparator()
        {
            return new Panel
            {
                Height = 1,
                BackColor = Border,
                Dock = DockStyle.Top,
                Margin = new Padding(0, 10, 0, 10)
            };
        }
    }
}
