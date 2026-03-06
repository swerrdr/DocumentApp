using System;
using System.Windows.Forms;

namespace DocumentApp
{
    public partial class InputDialog : Form
    {
        private Label lblPrompt = new Label();
        private TextBox txtInput = new TextBox();
        private Button btnOk = new Button();
        private Button btnCancel = new Button();

        public string UserInput { get; private set; }

        public InputDialog(string prompt)
        {
            this.Text = "Ввод данных";
            this.Size = new System.Drawing.Size(400, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            lblPrompt.Text = prompt;
            lblPrompt.Location = new System.Drawing.Point(10, 10);
            lblPrompt.Size = new System.Drawing.Size(360, 20);

            // Многострочный ввод (стр. 7-8 PDF)
            txtInput.Multiline = true;
            txtInput.Location = new System.Drawing.Point(10, 40);
            txtInput.Size = new System.Drawing.Size(360, 100);
            txtInput.ScrollBars = ScrollBars.Vertical;

            btnOk.Text = "OK";
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new System.Drawing.Point(190, 160);
            btnOk.Click += (s, e) => { UserInput = txtInput.Text; };

            btnCancel.Text = "Отмена";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new System.Drawing.Point(280, 160);

            this.Controls.Add(lblPrompt);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        private void InputDialog_Load(object sender, EventArgs e)
        {

        }
    }
}
