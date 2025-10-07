using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EncryptTool
{
    public partial class Form2 : Form
    {
        Form1 defaultForm;
        public Form2(Form1 form)
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.Name = "Encryption tool";
            this.defaultForm = form;
            this.FormClosing += Form2_FormClosing;
        }

       private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.defaultForm.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //Browse for the aspnet_regiis
        private void button1_Click(object sender, EventArgs e)
        {

             FolderBrowserDialog diag = new FolderBrowserDialog();
             diag.SelectedPath = "C:\\Windows\\Microsoft.NET\\Framework";
            diag.ShowNewFolderButton = false;
            diag.Description = "Select the Version of the folder containing the aspnet_regiis.";
             if (diag.ShowDialog() == System.Windows.Forms.DialogResult.OK)
              {
                Form1.aspnet_regiis = diag.SelectedPath;
                this.defaultForm.setPathText();
                this.defaultForm.setRegiisVersion(diag.SelectedPath);
                this.Close();
              }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
