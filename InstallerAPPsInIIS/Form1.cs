using Microsoft.Web.Administration;
using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using Application = Microsoft.Web.Administration.Application; // For Color

namespace InstallerAPPsInIIS
{
    public partial class paxeraHealth : Form
    {
        public paxeraHealth()
        {
            InitializeComponent();
            // Group radio buttons (assuming you added a GroupBox in designer or manually)
            standaloneRadio.CheckedChanged += Radio_CheckedChanged;
            underExistingRadio.CheckedChanged += Radio_CheckedChanged;
            browseButton.Click += BrowseButton_Click;
            installButton.Click += InstallButton_Click;

            // Default to standalone and hide status label
            standaloneRadio.Checked = true;
            statusLabel.Visible = false;
            LoadExistingSites();
        }

        private void LoadExistingSites()
        {
            try
            {
                using (ServerManager serverManager = new ServerManager())
                {
                    existingSitesCombo.Items.Clear();
                    foreach (Site site in serverManager.Sites)
                    {
                        existingSitesCombo.Items.Add(site.Name);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading IIS sites: " + ex.Message);
            }
        }

        private void Radio_CheckedChanged(object sender, EventArgs e)
        {
            existingSitesCombo.Enabled = underExistingRadio.Checked;
            portTextBox.Enabled = standaloneRadio.Checked;
        }

        private void BrowseButton_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    pathTextBox.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void InstallButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();
            string path = pathTextBox.Text.Trim();
            string port = portTextBox.Text.Trim();

            // Validate mandatory fields
            if (string.IsNullOrEmpty(name))
            {
                statusLabel.Text = "Error: Name is mandatory.";
                statusLabel.ForeColor = Color.Red;
                statusLabel.Visible = true;
                return;
            }
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path) || !File.Exists(Path.Combine(path, "web.config")))
            {
                statusLabel.Text = "Error: Provide a valid path with web.config.";
                statusLabel.ForeColor = Color.Red;
                statusLabel.Visible = true;
                return;
            }
            if (standaloneRadio.Checked && (string.IsNullOrEmpty(port) || !int.TryParse(port, out int portNum) || portNum <= 0))
            {
                statusLabel.Text = "Error: Provide a valid port number for standalone.";
                statusLabel.ForeColor = Color.Red;
                statusLabel.Visible = true;
                return;
            }

            try
            {
                using (ServerManager serverManager = new ServerManager())
                {
                    if (standaloneRadio.Checked)
                    {
                        int portNumber = int.Parse(port); // Safe due to prior validation
                        Site newSite = serverManager.Sites.Add(name, path, portNumber);
                        newSite.ServerAutoStart = true;
                        statusLabel.Text = $"Standalone site '{name}' created on port {portNumber}";
                        statusLabel.ForeColor = Color.Green;
                    }
                    else if (underExistingRadio.Checked)
                    {
                        if (existingSitesCombo.SelectedItem == null)
                        {
                            statusLabel.Text = "Error: Select an existing site.";
                            statusLabel.ForeColor = Color.Red;
                            statusLabel.Visible = true;
                            return;
                        }

                        string parentSiteName = existingSitesCombo.SelectedItem.ToString();
                        Site parentSite = serverManager.Sites[parentSiteName];
                        Application newApp = parentSite.Applications.Add("/" + name, path);
                        statusLabel.Text = $"Application '{name}' added under site '{parentSiteName}'";
                        statusLabel.ForeColor = Color.Green;
                    }

                    serverManager.CommitChanges();
                    statusLabel.Visible = true;
                    if (Directory.GetFiles(path).Length > 0)
                    {
                        statusLabel.Text += " Files verified in path.";
                    }
                    else
                    {
                        statusLabel.Text += " Warning: No files found in path after deployment.";
                    }
                }
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Error: " + ex.Message;
                statusLabel.ForeColor = Color.Red;
                statusLabel.Visible = true;
                System.IO.File.WriteAllText("error.log", ex.ToString());
            }
        }    
    }
}