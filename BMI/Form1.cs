using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BMI
{
    public partial class Form1 : Form
    {
        private NumericUpDown nudHeight;
        private NumericUpDown nudWeight;
        private NumericUpDown nudAge;
        private ComboBox cbGender;
        private Button btnCalculate;
        private Label lblBMI;
        private Label lblCategory;
        private ListBox lbHistory;
        private Button btnDelete;
        private Button btnClearAll;
        private List<BMIRecord> records;
        private string historyFile = "bmi_history.json";

        private Color targetBackColor;
        private Timer gradientTimer;
        private Timer resetTimer;

        public Form1()
        {
            SetupUI();
            LoadHistory();

            gradientTimer = new Timer();
            gradientTimer.Interval = 40;
            gradientTimer.Tick += GradientTimer_Tick;

            resetTimer = new Timer();
            resetTimer.Interval = 10000;
            resetTimer.Tick += (s, e) =>
            {
                StartGradientTransition(Color.FromArgb(30, 30, 35));
                resetTimer.Stop();
            };
        }

        private void SetupUI()
        {
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(30, 30, 35);

            // Кастомная рамка
            Panel titleBar = new Panel();
            titleBar.Dock = DockStyle.Top;
            titleBar.Height = 30;
            titleBar.BackColor = Color.FromArgb(20, 20, 25);
            titleBar.MouseDown += TitleBar_MouseDown;

            Button btnClose = new Button();
            btnClose.Text = "✖";
            btnClose.ForeColor = Color.GhostWhite;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.BorderColor = Color.White;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 20, 25);
            btnClose.BackColor = Color.Transparent;
            btnClose.Size = new Size(40, 30);
            btnClose.Dock = DockStyle.Right;
            btnClose.Click += (s, e) => this.Close();

            Button btnMinimize = new Button();
            btnMinimize.Text = "─";
            btnMinimize.ForeColor = Color.GhostWhite;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.BorderColor = Color.White;
            btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 20, 25);
            btnMinimize.BackColor = Color.Transparent;
            btnMinimize.Size = new Size(40, 30);
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            titleBar.Paint += (s, e) =>
            {
                using (Font font = new Font("Arial", 10, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.FromArgb(216, 240, 226)))
                using (Pen pen = new Pen(Color.FromArgb(214, 200, 222), 2))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, titleBar.Width - 1, titleBar.Height - 1);
                    e.Graphics.DrawString("Калькулятор ИМТ", font, brush, 12, 8);
                }
            };

            titleBar.Controls.Add(btnMinimize);
            titleBar.Controls.Add(btnClose);
            this.Controls.Add(titleBar);

            int topOffset = 50;

            Label lblHeight = new Label()
            {
                Text = "Рост (см):",
                ForeColor = Color.White,
                Location = new Point(20, topOffset + 0),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            nudHeight = new NumericUpDown() 
            { 
                Location = new Point(130, topOffset + 0), 
                Size = new Size(100, 25), Minimum = 50, 
                Maximum = 250, Value = 170, 
                BackColor = Color.FromArgb(50, 50, 55), 
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            Label lblWeight = new Label() 
            { 
                Text = "Вес (кг):", 
                ForeColor = Color.White, 
                Location = new Point(20, topOffset + 40), 
                Size = new Size(100, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            nudWeight = new NumericUpDown()
            {
                Location = new Point(130, topOffset + 40),
                Size = new Size(100, 25),
                Minimum = 10,
                Maximum = 300,
                Value = 70,
                BackColor = Color.FromArgb(50, 50, 55),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            Label lblAge = new Label() 
            { 
                Text = "Возраст (лет):", 
                ForeColor = Color.White, 
                Location = new Point(20, topOffset + 80), 
                Size = new Size(100, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            nudAge = new NumericUpDown() 
            { 
                Location = new Point(130, topOffset + 80), 
                Size = new Size(100, 25), 
                Minimum = 1, 
                Maximum = 120, 
                Value = 30, 
                BackColor = Color.FromArgb(50, 50, 55), 
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            Label lblGender = new Label() 
            { 
                Text = "Пол:", 
                ForeColor = Color.White, 
                Location = new Point(20, topOffset + 120), 
                Size = new Size(100, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            cbGender = new ComboBox()
            {
                Location = new Point(130, topOffset + 120),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(50, 50, 55),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            cbGender.Items.AddRange(new string[] { "Мужской", "Женский" });
            cbGender.SelectedIndex = 0;

            btnCalculate = new Button() 
            {
                Text = "Рассчитать ИМТ", 
                Location = new Point(20, topOffset + 170), 
                Size = new Size(210, 40), 
                BackColor = Color.FromArgb(74, 150, 99), 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
            };
            btnCalculate.Click += BtnCalculate_Click;

            lblBMI = new Label() 
            {
                Text = "ИМТ: --", 
                ForeColor = Color.White, 
                Location = new Point(20, topOffset + 230), 
                Size = new Size(210, 30), 
                Font = new Font("Arial", 12, FontStyle.Bold), 
                TextAlign = ContentAlignment.MiddleCenter,
            };

            lblCategory = new Label() 
            { 
                Text = "Введите данные", 
                ForeColor = Color.White, 
                Location = new Point(20, topOffset + 270), 
                Size = new Size(210, 30), 
                Font = new Font("Arial", 12), 
                TextAlign = ContentAlignment.MiddleCenter,
            };

            Label lblHistory = new Label() 
            {
                Text = "История расчётов:", 
                ForeColor = Color.White, 
                Location = new Point(260, topOffset + 0), 
                Size = new Size(200, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
            };

            lbHistory = new ListBox()
            {
                Location = new Point(260, topOffset + 30),
                Size = new Size(200, 350),
                BackColor = Color.FromArgb(50, 50, 55),
                ForeColor = Color.White,
                HorizontalScrollbar = true
            };
            lbHistory.SelectedIndexChanged += LbHistory_SelectedIndexChanged;

            btnDelete = new Button()
            {
                Text = "Удалить",
                Location = new Point(260, topOffset + 390),
                Size = new Size(95, 30),
                BackColor = Color.FromArgb(200, 80, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
            };
            btnDelete.Click += BtnDelete_Click;

            btnClearAll = new Button() 
            {
                Text = "Очистить всё", 
                Location = new Point(365, topOffset + 390), 
                Size = new Size(95, 30), 
                BackColor = Color.FromArgb(200, 80, 80), 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnClearAll.Click += BtnClearAll_Click;

            Controls.Add(lblHeight);
            Controls.Add(nudHeight);
            Controls.Add(lblWeight);
            Controls.Add(nudWeight);
            Controls.Add(lblAge);
            Controls.Add(nudAge);
            Controls.Add(lblGender);
            Controls.Add(cbGender);
            Controls.Add(btnCalculate);
            Controls.Add(lblBMI);
            Controls.Add(lblCategory);
            Controls.Add(lblHistory);
            Controls.Add(lbHistory);
            Controls.Add(btnDelete);
            Controls.Add(btnClearAll);
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            // Отключаем обработчик выбора в истории
            lbHistory.SelectedIndexChanged -= LbHistory_SelectedIndexChanged;

            double heightCm = (double)nudHeight.Value;
            double weightKg = (double)nudWeight.Value;
            int age = (int)nudAge.Value;
            string gender = cbGender.SelectedItem.ToString();

            double heightM = heightCm / 100.0;
            double bmi = weightKg / (heightM * heightM);
            bmi = Math.Round(bmi, 1);

            string category;
            if (bmi < 18.5) category = "Недостаточная масса";
            else if (bmi < 25) category = "Нормальная масса";
            else if (bmi < 30) category = "Избыточная масса";
            else category = "Ожирение";

            lblBMI.Text = $"ИМТ: {bmi}";
            lblCategory.Text = category;

            if (category == "Недостаточная масса") StartGradientTransition(Color.SkyBlue);
            else if (category == "Нормальная масса") StartGradientTransition(Color.LightGreen);
            else if (category == "Избыточная масса") StartGradientTransition(Color.Gold);
            else StartGradientTransition(Color.Salmon);

            BMIRecord record = new BMIRecord
            {
                Id = records.Count > 0 ? records[records.Count - 1].Id + 1 : 1,
                Date = DateTime.Now,
                HeightCm = heightCm,
                WeightKg = weightKg,
                Age = age,
                Gender = gender,
                BMI = bmi,
                Category = category
            };
            records.Add(record);
            SaveHistory();
            UpdateHistoryList();

            // Включаем обработчик обратно
            lbHistory.SelectedIndexChanged += LbHistory_SelectedIndexChanged;
        }

        private void LoadHistory()
        {
            if (File.Exists(historyFile))
            {
                string json = File.ReadAllText(historyFile);
                records = JsonConvert.DeserializeObject<List<BMIRecord>>(json) ?? new List<BMIRecord>();
            }
            else
            {
                records = new List<BMIRecord>();
            }
            UpdateHistoryList();
        }

        private void SaveHistory()
        {
            string json = JsonConvert.SerializeObject(records, Formatting.Indented);
            File.WriteAllText(historyFile, json);
        }

        private void UpdateHistoryList()
        {
            Color textColor = GetContrastColor(this.BackColor);
            lblBMI.ForeColor = textColor;
            lblCategory.ForeColor = textColor;
            lbHistory.SelectedIndexChanged -= LbHistory_SelectedIndexChanged;
            lbHistory.DataSource = null;
            lbHistory.DataSource = records;
            lbHistory.DisplayMember = "ToString";
            lbHistory.SelectedIndexChanged += LbHistory_SelectedIndexChanged;
        }

        private void LbHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbHistory.SelectedItem != null)
            {
                BMIRecord rec = (BMIRecord)lbHistory.SelectedItem;
                nudHeight.Value = (decimal)rec.HeightCm;
                nudWeight.Value = (decimal)rec.WeightKg;
                nudAge.Value = rec.Age;
                cbGender.SelectedItem = rec.Gender;
                lblBMI.Text = $"ИМТ: {rec.BMI}";
                lblCategory.Text = rec.Category;
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lbHistory.SelectedItem != null)
            {
                records.Remove((BMIRecord)lbHistory.SelectedItem);
                SaveHistory();
                UpdateHistoryList();
            }
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            records.Clear();
            SaveHistory();
            UpdateHistoryList();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(Color.FromArgb(214, 200, 222), 2))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }
        }

        private void StartGradientTransition(Color newColor)
        {
            targetBackColor = newColor;
            gradientTimer.Start();

            resetTimer?.Stop();
            resetTimer?.Start();
        }
        private Color GetContrastColor(Color backColor)
        {
            // Вычисляем яркость цвета фона
            int brightness = (int)(backColor.R * 0.299 + backColor.G * 0.587 + backColor.B * 0.114);
            return brightness > 128 ? Color.Black : Color.White;
        }
        private void UpdateTextColors()
        {
            Color textColor = GetContrastColor(this.BackColor);

            lblBMI.ForeColor = textColor;
            lblCategory.ForeColor = textColor;

            // Добавь другие элементы, если нужно
            // Например, для всех Label:
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label)
                    ctrl.ForeColor = textColor;
            }
        }

        private void GradientTimer_Tick(object sender, EventArgs e)
        {
            if (this.BackColor == targetBackColor)
            {
                gradientTimer.Stop();
                return;
            }

            // Сдвигаемся к целевому цвету на 5% за тик (вместо 50%)
            int r = this.BackColor.R + (int)((targetBackColor.R - this.BackColor.R) * 0.05);
            int g = this.BackColor.G + (int)((targetBackColor.G - this.BackColor.G) * 0.05);
            int b = this.BackColor.B + (int)((targetBackColor.B - this.BackColor.B) * 0.05);

            this.BackColor = Color.FromArgb(r, g, b);
            UpdateTextColors();
        }
    }
}