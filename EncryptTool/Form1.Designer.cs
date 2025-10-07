namespace EncryptTool
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.encryptButton = new System.Windows.Forms.Button();
            this.folderLocation = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.regiisVersion = new System.Windows.Forms.Label();
            this.Locate = new System.Windows.Forms.LinkLabel();
            this.aspnet_path = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(70, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Encryption Tool v1.0.0";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(65, 151);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(177, 35);
            this.button1.TabIndex = 1;
            this.button1.Text = "Browse Web Folder";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // encryptButton
            // 
            this.encryptButton.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.encryptButton.Enabled = false;
            this.encryptButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.encryptButton.Location = new System.Drawing.Point(65, 192);
            this.encryptButton.Name = "encryptButton";
            this.encryptButton.Size = new System.Drawing.Size(177, 37);
            this.encryptButton.TabIndex = 2;
            this.encryptButton.Text = "Encrypt Web Config";
            this.encryptButton.UseVisualStyleBackColor = false;
            this.encryptButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // folderLocation
            // 
            this.folderLocation.AutoSize = true;
            this.folderLocation.Location = new System.Drawing.Point(70, 279);
            this.folderLocation.MaximumSize = new System.Drawing.Size(170, 0);
            this.folderLocation.MinimumSize = new System.Drawing.Size(170, 0);
            this.folderLocation.Name = "folderLocation";
            this.folderLocation.Size = new System.Drawing.Size(170, 13);
            this.folderLocation.TabIndex = 3;
            this.folderLocation.Text = "SELECTED FOLDER";
            this.folderLocation.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.folderLocation.Click += new System.EventHandler(this.label2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(122, 259);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "File path";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // regiisVersion
            // 
            this.regiisVersion.AutoSize = true;
            this.regiisVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.regiisVersion.Location = new System.Drawing.Point(97, 55);
            this.regiisVersion.Name = "regiisVersion";
            this.regiisVersion.Size = new System.Drawing.Size(112, 13);
            this.regiisVersion.TabIndex = 5;
            this.regiisVersion.Text = "Aspnet_regiis path";
            this.regiisVersion.Click += new System.EventHandler(this.label3_Click);
            // 
            // Locate
            // 
            this.Locate.AutoSize = true;
            this.Locate.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.Locate.Location = new System.Drawing.Point(107, 93);
            this.Locate.Name = "Locate";
            this.Locate.Size = new System.Drawing.Size(95, 13);
            this.Locate.TabIndex = 6;
            this.Locate.TabStop = true;
            this.Locate.Text = "Change regiis path";
            this.Locate.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.Locate_LinkClicked);
            // 
            // aspnet_path
            // 
            this.aspnet_path.AutoSize = true;
            this.aspnet_path.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aspnet_path.Location = new System.Drawing.Point(29, 68);
            this.aspnet_path.MaximumSize = new System.Drawing.Size(300, 0);
            this.aspnet_path.Name = "aspnet_path";
            this.aspnet_path.Size = new System.Drawing.Size(255, 13);
            this.aspnet_path.TabIndex = 7;
            this.aspnet_path.Text = "C:\\Windows\\Microsoft.NET\\Framework\\v4.0.30319";
            this.aspnet_path.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.aspnet_path.Click += new System.EventHandler(this.label4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(314, 361);
            this.Controls.Add(this.aspnet_path);
            this.Controls.Add(this.Locate);
            this.Controls.Add(this.regiisVersion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.folderLocation);
            this.Controls.Add(this.encryptButton);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Encryption Tool";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button encryptButton;
        private System.Windows.Forms.Label folderLocation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label regiisVersion;
        private System.Windows.Forms.LinkLabel Locate;
        private System.Windows.Forms.Label aspnet_path;
    }
}

