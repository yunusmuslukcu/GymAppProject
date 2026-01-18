using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace GymAppPresentation
{
    public static class UIHelper
    {
        // Modern uyumlu renkler - Mavi tonları
        public static readonly Color PrimaryBlue = Color.FromArgb(41, 128, 185);        // Ana mavi
        public static readonly Color LightBlue = Color.FromArgb(52, 152, 219);          // Açık mavi
        public static readonly Color DarkBlue = Color.FromArgb(44, 62, 80);             // Koyu mavi
        public static readonly Color BackgroundColor = Color.FromArgb(236, 240, 241);   // Açık gri arka plan
        public static readonly Color SidebarColor = Color.FromArgb(189, 195, 199);      // Sidebar gri
        public static readonly Color GroupBoxColor = Color.PeachPuff;                   // PeachPuff rengi

        // Gölge efekti için Windows API
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);

        // Buton stillerini uygula - HEPSİ MAVİ + Yumuşak köşeler + Gölge
        public static void StyleButton(Button button, Color backColor, Color foreColor)
        {
            // Tüm butonlar mavi olsun
            button.BackColor = PrimaryBlue;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Padding = new Padding(10, 5, 10, 5);
            
            // Buton boyutunu büyüt - Yazılar sığsın
            if (button.Width < 120) button.Width = 120;
            if (button.Height < 40) button.Height = 40;

            // Yumuşak köşeler
            button.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, button.Width, button.Height, 15, 15));
            button.Resize += (s, e) =>
            {
                button.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, button.Width, button.Height, 15, 15));
            };

            // Gölge efekti için Paint event
            button.Paint += (s, e) =>
            {
                // Gölge çizimi
                using (GraphicsPath path = GetRoundedRectPath(new Rectangle(2, 2, button.Width - 4, button.Height - 4), 15))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (PathGradientBrush shadowBrush = new PathGradientBrush(path))
                    {
                        shadowBrush.CenterColor = button.BackColor;
                        shadowBrush.SurroundColors = new[] { Color.FromArgb(50, 0, 0, 0) };
                    }
                }
            };

            // Hover efekti - Daha açık mavi
            button.MouseEnter += (s, e) => {
                button.BackColor = LightBlue;
            };
            button.MouseLeave += (s, e) => {
                button.BackColor = PrimaryBlue;
            };
        }

        // DataGridView stilini uygula + Gölge + Margin
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.DefaultCellStyle.SelectionBackColor = PrimaryBlue;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black; // Yazı rengi siyah
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.Padding = new Padding(5);
            dgv.BackgroundColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = DarkBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
            dgv.ColumnHeadersHeight = 45;
            dgv.RowTemplate.Height = 40;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;

            // Margin ekle - Alta yapışmasın
            //dgv.Margin = new Padding(15, 15, 15, 20);

            // Gölge efekti
            dgv.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, dgv.ClientRectangle,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid);
            };
        }

        // GroupBox stilini uygula + Gölge
        public static void StyleGroupBox(GroupBox groupBox)
        {
            groupBox.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            groupBox.ForeColor = DarkBlue;
            groupBox.BackColor = GroupBoxColor;
            groupBox.Padding = new Padding(15);

            // Gölge efekti için custom paint
            groupBox.Paint += (s, e) =>
            {
                // Gölge çizimi
                Rectangle rect = new Rectangle(0, 0, groupBox.Width - 1, groupBox.Height - 1);
                using (Pen shadowPen = new Pen(Color.FromArgb(100, 0, 0, 0), 3))
                {
                    e.Graphics.DrawRectangle(shadowPen, rect);
                }

                // Border çizimi
                using (Pen borderPen = new Pen(Color.FromArgb(200, 200, 200), 1))
                {
                    e.Graphics.DrawRectangle(borderPen, rect);
                }
            };
        }

        // Panel stilini uygula (Sol sidebar için) + Gölge
        public static void StyleSidebarPanel(Panel panel)
        {
            panel.BackColor = SidebarColor;
            panel.Padding = new Padding(10);

            // Gölge efekti
            panel.Paint += (s, e) =>
            {
                // Sağ tarafa gölge
                using (LinearGradientBrush shadowBrush = new LinearGradientBrush(
                    new Rectangle(panel.Width - 5, 0, 5, panel.Height),
                    Color.FromArgb(100, 0, 0, 0),
                    Color.Transparent,
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(shadowBrush, panel.Width - 5, 0, 5, panel.Height);
                }
            };
        }

        // Ana form arka plan rengi - Kırmızı yerine açık gri
        public static void StyleMainBackground(Control control)
        {
            control.BackColor = BackgroundColor;
        }

        // TextBox stilini uygula + Gölge
        public static void StyleTextBox(TextBox textBox)
        {
            textBox.Font = new Font("Segoe UI", 10F);
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
            textBox.Margin = new Padding(0);
            textBox.Padding = new Padding(5);
            textBox.Height = 28;

            // Gölge efekti için Paint event
            textBox.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, textBox.ClientRectangle,
                    Color.FromArgb(180, 180, 180), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(180, 180, 180), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 2, ButtonBorderStyle.Solid);
            };

            // Focus efekti
            textBox.Enter += (s, e) =>
            {
                textBox.BackColor = Color.FromArgb(245, 250, 255);
            };
            textBox.Leave += (s, e) =>
            {
                textBox.BackColor = Color.White;
            };
        }

        // ComboBox stilini uygula + Gölge + Belirgin Border
        public static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.Font = new Font("Segoe UI", 10F);
            comboBox.FlatStyle = FlatStyle.Standard; // Standard style for visible border
            comboBox.BackColor = Color.White;
            comboBox.Margin = new Padding(0, 0, 0, 5); // Alt margin ekle
            comboBox.DropDownHeight = 200; // Dropdown yüksekliği
            comboBox.IntegralHeight = false; // Tam yükseklik kontrolü
            
            // Border rengi için Paint event
            comboBox.Paint += (s, e) =>
            {
                // Dış çizgi (border)
                using (Pen borderPen = new Pen(Color.FromArgb(120, 120, 120), 1))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, comboBox.Width - 1, comboBox.Height - 1);
                }
            };
        }

        // NumericUpDown stilini uygula + Gölge
        public static void StyleNumericUpDown(NumericUpDown numericUpDown)
        {
            numericUpDown.Font = new Font("Segoe UI", 10F);
            numericUpDown.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown.BackColor = Color.White;
            numericUpDown.Margin = new Padding(0);
            numericUpDown.Height = 28;

            // Gölge efekti için Paint event
            numericUpDown.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, numericUpDown.ClientRectangle,
                    Color.FromArgb(180, 180, 180), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(180, 180, 180), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 2, ButtonBorderStyle.Solid);
            };
        }

        // DateTimePicker stilini uygula + Gölge
        public static void StyleDateTimePicker(DateTimePicker dateTimePicker)
        {
            dateTimePicker.Font = new Font("Segoe UI", 10F);
            dateTimePicker.CalendarMonthBackground = Color.White;
            dateTimePicker.Height = 28;

            // Gölge efekti için Paint event
            dateTimePicker.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, dateTimePicker.ClientRectangle,
                    Color.FromArgb(180, 180, 180), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(180, 180, 180), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 2, ButtonBorderStyle.Solid);
            };
        }

        // Yumuşak köşeler için yardımcı metod
        private static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
