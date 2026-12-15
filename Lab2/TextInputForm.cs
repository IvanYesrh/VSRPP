using System;
using System.Windows.Forms;

namespace Lab2
{
    public partial class TextInputForm : Form
    {
        public string InputText { get; private set; }

        public TextInputForm(string currentText)
        {
            InitializeComponent();
            txtInput.Text = currentText;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            InputText = txtInput.Text;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}