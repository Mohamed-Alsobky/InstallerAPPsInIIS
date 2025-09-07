namespace InstallerAPPsInIIS
{
    partial class paxeraHealth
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.portTextBox = new System.Windows.Forms.TextBox();
            this.standaloneRadio = new System.Windows.Forms.RadioButton();
            this.underExistingRadio = new System.Windows.Forms.RadioButton();
            this.existingSitesCombo = new System.Windows.Forms.ComboBox();
            this.browseButton = new System.Windows.Forms.Button();
            this.pathTextBox = new System.Windows.Forms.TextBox();
            this.installButton = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.headerLabel = new System.Windows.Forms.Label();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "Port :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Navy;
            this.label3.Location = new System.Drawing.Point(20, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Existing Sites:";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusLabel.ForeColor = System.Drawing.Color.DarkOrange;
            this.statusLabel.Location = new System.Drawing.Point(15, 344);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(66, 15);
            this.statusLabel.TabIndex = 3;
            this.statusLabel.Text = "statusLabel";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Visible = false;
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(120, 17);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(300, 20);
            this.nameTextBox.TabIndex = 4;
            // 
            // portTextBox
            // 
            this.portTextBox.Location = new System.Drawing.Point(120, 57);
            this.portTextBox.Name = "portTextBox";
            this.portTextBox.Size = new System.Drawing.Size(300, 20);
            this.portTextBox.TabIndex = 5;
            // 
            // standaloneRadio
            // 
            this.standaloneRadio.AutoSize = true;
            this.standaloneRadio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.standaloneRadio.Location = new System.Drawing.Point(120, 150);
            this.standaloneRadio.Name = "standaloneRadio";
            this.standaloneRadio.Size = new System.Drawing.Size(106, 19);
            this.standaloneRadio.TabIndex = 6;
            this.standaloneRadio.TabStop = true;
            this.standaloneRadio.Text = "Standalone Site";
            this.standaloneRadio.UseVisualStyleBackColor = true;
            // 
            // underExistingRadio
            // 
            this.underExistingRadio.AutoSize = true;
            this.underExistingRadio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.underExistingRadio.Location = new System.Drawing.Point(250, 150);
            this.underExistingRadio.Name = "underExistingRadio";
            this.underExistingRadio.Size = new System.Drawing.Size(122, 19);
            this.underExistingRadio.TabIndex = 7;
            this.underExistingRadio.TabStop = true;
            this.underExistingRadio.Text = "Under Existing Site";
            this.underExistingRadio.UseVisualStyleBackColor = true;
            // 
            // existingSitesCombo
            // 
            this.existingSitesCombo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.existingSitesCombo.FormattingEnabled = true;
            this.existingSitesCombo.Location = new System.Drawing.Point(120, 197);
            this.existingSitesCombo.Name = "existingSitesCombo";
            this.existingSitesCombo.Size = new System.Drawing.Size(300, 23);
            this.existingSitesCombo.TabIndex = 8;
            // 
            // browseButton
            // 
            this.browseButton.BackColor = System.Drawing.Color.Navy;
            this.browseButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.browseButton.ForeColor = System.Drawing.Color.White;
            this.browseButton.Location = new System.Drawing.Point(20, 97);
            this.browseButton.Name = "browseButton";
            this.browseButton.Size = new System.Drawing.Size(100, 30);
            this.browseButton.TabIndex = 9;
            this.browseButton.Text = "Browse Path";
            this.browseButton.UseVisualStyleBackColor = false;
            // 
            // pathTextBox
            // 
            this.pathTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pathTextBox.Location = new System.Drawing.Point(120, 100);
            this.pathTextBox.Name = "pathTextBox";
            this.pathTextBox.ReadOnly = true;
            this.pathTextBox.Size = new System.Drawing.Size(300, 23);
            this.pathTextBox.TabIndex = 10;
            // 
            // installButton
            // 
            this.installButton.BackColor = System.Drawing.Color.Navy;
            this.installButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.installButton.ForeColor = System.Drawing.Color.White;
            this.installButton.Location = new System.Drawing.Point(180, 250);
            this.installButton.Name = "installButton";
            this.installButton.Size = new System.Drawing.Size(120, 40);
            this.installButton.TabIndex = 11;
            this.installButton.Text = "Install to IIS";
            this.installButton.UseVisualStyleBackColor = false;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.Navy;
            this.headerPanel.Controls.Add(this.logoPictureBox);
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(450, 50);
            this.headerPanel.TabIndex = 12;
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.Image = global::InstallerAPPsInIIS.Properties.Resources.favicon___Copy;
            this.logoPictureBox.Location = new System.Drawing.Point(10, 5);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(50, 40);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 1;
            this.logoPictureBox.TabStop = false;
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(70, 10);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(159, 25);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "paxeraHealth IIS";
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.label1);
            this.mainPanel.Controls.Add(this.label2);
            this.mainPanel.Controls.Add(this.label3);
            this.mainPanel.Controls.Add(this.statusLabel);
            this.mainPanel.Controls.Add(this.nameTextBox);
            this.mainPanel.Controls.Add(this.portTextBox);
            this.mainPanel.Controls.Add(this.standaloneRadio);
            this.mainPanel.Controls.Add(this.underExistingRadio);
            this.mainPanel.Controls.Add(this.existingSitesCombo);
            this.mainPanel.Controls.Add(this.browseButton);
            this.mainPanel.Controls.Add(this.pathTextBox);
            this.mainPanel.Controls.Add(this.installButton);
            this.mainPanel.Location = new System.Drawing.Point(0, 50);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(20);
            this.mainPanel.Size = new System.Drawing.Size(450, 388);
            this.mainPanel.TabIndex = 13;
            // 
            // paxeraHealth
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(450, 437);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "paxeraHealth";
            this.Text = "paxeraHealth IIS Installer";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox portTextBox;
        private System.Windows.Forms.RadioButton standaloneRadio;
        private System.Windows.Forms.RadioButton underExistingRadio;
        private System.Windows.Forms.ComboBox existingSitesCombo;
        private System.Windows.Forms.Button browseButton;
        private System.Windows.Forms.TextBox pathTextBox;
        private System.Windows.Forms.Button installButton;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Panel mainPanel;
    }
}