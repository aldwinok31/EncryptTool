using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EncryptTool
{
    public partial class Form1 : Form
    {

        private string folder;
        public static string aspnet_regiis = Properties.Settings.Default.frameworkpath;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            this.Name = "Encryption tool";
          
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //Encrypt File
        private void button2_Click(object sender, EventArgs e)
        {
            runRegiis();
        }

        //Browse File
        private void button1_Click(object sender, EventArgs e)
        {
            openBrowseForm();
        }

        public void setPathText()
        {
            aspnet_path.Text = aspnet_regiis;
        }

        public void setRegiisVersion(string version)
        {
        }
        private void openBrowseForm ()
        {
            FolderBrowserDialog diag = new FolderBrowserDialog();
            if (diag.ShowDialog()  == System.Windows.Forms.DialogResult.OK)
            {
                this.folder = diag.SelectedPath;
                folderLocation.Text = this.folder;
                encryptButton.Enabled = true;
               
            }
        
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        //Encrypt The connectionString
        private void runRegiis()
        {
            string strCMDLine = "/C  " + aspnet_regiis + "\\aspnet_regiis.exe -pef \"connectionStrings\" " 
                + " \""+ this.folder +"\" " ;

            System.Diagnostics.Process process = System.Diagnostics.Process.Start("CMD.exe", strCMDLine);
            process.WaitForExit();
            process.Close();

        


        }

        private void runDialog()
        {
            Form2 resultDialog = new Form2(this);

            if(resultDialog.ShowDialog(this) == DialogResult.OK) {

            }
            else
            {

            }

            resultDialog.Dispose();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Locate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
         
            /* FolderBrowserDialog diag = new FolderBrowserDialog();
             diag.SelectedPath = "C:\\Windows\\Microsoft.NET\\Framework"; 
             if (diag.ShowDialog() == System.Windows.Forms.DialogResult.OK)
              {

              }*/

            Form2 form = new Form2(this);
            form.Tag = this;
            form.Show(this);
            Hide();

            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
