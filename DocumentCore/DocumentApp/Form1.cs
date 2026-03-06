using System;
using System.Drawing;
using System.Windows.Forms;
using DocumentCore;

namespace DocumentApp
{
    public partial class Form1 : Form
    {
        private DocumentBuilder _builder = new DocumentBuilder();

        // Только те элементы, что были в PDF
        private Button btnAddHeader;
        private Button btnAddText;
        private Button btnAddList;
        private Button btnAddTable;
        private Button btnRemove;
        private Button btnBuild;
        private ListBox listBlocks;
        private RichTextBox txtResult;

        public Form1()
        {
            // Теперь этот метод живет только здесь
            MyInitializeComponent();
        }

        private void MyInitializeComponent()
        {
            this.Text = "Конструктор документов";
            this.Size = new Size(800, 550);

            // Кнопки (располагаем в один столбик, как в лабе)
            btnAddHeader = CreateBtn("Добавить Заголовок", 20);
            btnAddHeader.Click += (s, e) => AddBlockWithDialog(new HeaderBlock(), "Заголовок");

            btnAddText = CreateBtn("Добавить Текст", 60);
            btnAddText.Click += (s, e) => AddBlockWithDialog(new TextBlock(), "Текст");

            btnAddList = CreateBtn("Добавить Список", 100);
            btnAddList.Click += (s, e) => AddBlockWithDialog(new ListBlock(), "Элементы списка");

            btnAddTable = CreateBtn("Добавить Таблицу", 140);
            btnAddTable.Click += (s, e) => AddBlockWithDialog(new TableBlock(), "Данные таблицы");

            btnRemove = CreateBtn("Удалить выбранный", 200);
            btnRemove.Click += btnRemove_Click;

            btnBuild = CreateBtn("Собрать отчет", 250);
            btnBuild.BackColor = Color.LightGray;
            btnBuild.Click += (s, e) => { txtResult.Text = _builder.Build(); };

            // Список и текстовое табло
            listBlocks = new ListBox() { Location = new Point(200, 20), Size = new Size(250, 450) };
            txtResult = new RichTextBox() { Location = new Point(470, 20), Size = new Size(300, 450), ReadOnly = true };

            this.Controls.Add(btnAddHeader);
            this.Controls.Add(btnAddText);
            this.Controls.Add(btnAddList);
            this.Controls.Add(btnAddTable);
            this.Controls.Add(btnRemove);
            this.Controls.Add(btnBuild);
            this.Controls.Add(listBlocks);
            this.Controls.Add(txtResult);
        }

        // Логика добавления через InputDialog (из 2-й лабы)
        private void AddBlockWithDialog(IBlock block, string prompt)
        {
            using (var dialog = new InputDialog($"Введите {prompt}:"))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    block.SetContent(dialog.UserInput);
                    _builder.AddBlock(block);
                    UpdateList();
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listBlocks.SelectedIndex != -1)
            {
                _builder.RemoveBlock(listBlocks.SelectedIndex);
                UpdateList();
            }
        }

        private void UpdateList()
        {
            listBlocks.Items.Clear();
            foreach (var block in _builder.GetBlocks())
            {
                listBlocks.Items.Add(block.GetName());
            }
        }

        // Помощник для создания кнопок, чтобы не дублировать код
        private Button CreateBtn(string text, int y)
        {
            return new Button() { Text = text, Location = new Point(20, y), Size = new Size(150, 30) };
        }
    }
}
