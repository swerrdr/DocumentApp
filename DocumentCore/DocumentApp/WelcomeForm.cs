using System;
using System.Drawing;
using System.Windows.Forms;

namespace DocumentApp
{
    public partial class WelcomeForm : Form
    {
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblDescription;
        private Label lblVersion;
        private Button btnStart;
        private Button btnExit;

        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Конструктор документов";
            this.Size = new Size(600, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(248, 248, 248);
            
            lblTitle = new Label();
            lblTitle.Text = "📄 Конструктор Документов"; // Эмодзи: Win + .
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 120, 215);
            lblTitle.Location = new Point(50, 50);
            lblTitle.AutoSize = true;

            lblSubtitle = new Label();
            lblSubtitle.Text = "Создавайте структурированные документы легко!";
            lblSubtitle.Font = new Font("Segoe UI", 12);
            lblSubtitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblSubtitle.Location = new Point(110, 95);
            lblSubtitle.AutoSize = true;

            lblDescription = new Label();
            lblDescription.Text = "Эта программа позволяет создавать документы из различных блоков:\n\n" +
                                 "  📑 Заголовки\n" +
                                 "  📝 Текстовые блоки\n" +
                                 "  📋 Маркированные списки\n" +
                                 "  📊 Таблицы\n\n" +
                                 "Вы можете сохранять документы в файлы и загружать их позже.";
            lblDescription.Font = new Font("Segoe UI", 10);
            lblDescription.ForeColor = Color.FromArgb(60, 60, 60);
            lblDescription.Location = new Point(80, 160);
            lblDescription.Size = new Size(450, 180);
            lblDescription.TextAlign = ContentAlignment.TopLeft;

            lblVersion = new Label();
            lblVersion.Text = "Версия 2.0 | Лабораторная работа по ООП";
            lblVersion.Font = new Font("Segoe UI", 9);
            lblVersion.ForeColor = Color.FromArgb(150, 150, 150);
            lblVersion.Location = new Point(170, 350);
            lblVersion.AutoSize = true;

            btnStart = new Button();
            btnStart.Text = "▶ Начать работу";
            btnStart.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            btnStart.BackColor = Color.FromArgb(0, 120, 215);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(200, 400);
            btnStart.Size = new Size(200, 50);
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Click += BtnStart_Click;

            btnExit = new Button();
            btnExit.Text = "✕ Выход";
            btnExit.Font = new Font("Segoe UI", 10);
            btnExit.Location = new Point(240, 455);
            btnExit.Size = new Size(120, 35);
            btnExit.BackColor = Color.FromArgb(220, 53, 69);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += BtnExit_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(lblDescription);
            this.Controls.Add(lblVersion);
            this.Controls.Add(btnStart);
            this.Controls.Add(btnExit);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Hide();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
