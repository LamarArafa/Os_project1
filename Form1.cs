using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Os_project1
{
    public partial class Form1 : Form
    {
        // Stores previous folder paths for Back navigation
        private Stack<string> pathHistory = new Stack<string>();

        // Stores the current folder path
        private string currentPath = "";

        public Form1()
        {
            InitializeComponent();

            SetupListView();
            LoadDrives();

            // Button events
            btnBack.Click += btnBack_Click;
            btnUp.Click += btnUp_Click;
            btnRefresh.Click += btnRefresh_Click;

            // Navigation events
            treeViewFolders.BeforeExpand += treeViewFolders_BeforeExpand;
            treeViewFolders.AfterSelect += treeViewFolders_AfterSelect;

            // File events
            listViewFiles.DoubleClick += listViewFiles_DoubleClick;
            listViewFiles.SelectedIndexChanged += listViewFiles_SelectedIndexChanged;
        }

        // 1. Configure ListView
        private void SetupListView()
        {
            listViewFiles.View = View.Details;
            listViewFiles.FullRowSelect = true;
            listViewFiles.GridLines = true;
            listViewFiles.MultiSelect = false;

            listViewFiles.Columns.Clear();

            listViewFiles.Columns.Add("Name", 180);
            listViewFiles.Columns.Add("Type", 100);
            listViewFiles.Columns.Add("Size", 100);
            listViewFiles.Columns.Add("Date Modified", 150);
        }

        // 2. Load available drives
        private void LoadDrives()
        {
            treeViewFolders.Nodes.Clear();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name);

                node.Tag = drive.RootDirectory.FullName;
                node.Nodes.Add("Loading...");

                treeViewFolders.Nodes.Add(node);
            }
        }

        // 3. Load folders when expanding TreeView
        private void treeViewFolders_BeforeExpand(
            object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;

            if (node.Nodes.Count != 1 ||
                node.Nodes[0].Text != "Loading...")
                return;

            node.Nodes.Clear();

            string path = node.Tag.ToString();

            try
            {
                foreach (string folder in Directory.GetDirectories(path))
                {
                    TreeNode child = new TreeNode(
                        Path.GetFileName(folder));

                    child.Tag = folder;
                    child.Nodes.Add("Loading...");

                    node.Nodes.Add(child);
                }
            }
            catch (UnauthorizedAccessException)
            {
                node.Nodes.Add("Access Denied");
            }
            catch (IOException)
            {
                node.Nodes.Add("Cannot Access Folder");
            }
        }

        // 4. Display files and folders
        private void DisplayContents(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                    return;

                currentPath = path;
                txtPath.Text = path;

                listViewFiles.Items.Clear();

                // Display folders
                foreach (string folder in Directory.GetDirectories(path))
                {
                    DirectoryInfo info = new DirectoryInfo(folder);

                    ListViewItem item = new ListViewItem(info.Name);

                    item.SubItems.Add("Folder");
                    item.SubItems.Add("-");
                    item.SubItems.Add(info.LastWriteTime.ToString());

                    item.Tag = folder;

                    listViewFiles.Items.Add(item);
                }

                // Display files
                foreach (string file in Directory.GetFiles(path))
                {
                    FileInfo info = new FileInfo(file);

                    ListViewItem item = new ListViewItem(info.Name);

                    item.SubItems.Add(info.Extension);
                    item.SubItems.Add(info.Length.ToString());
                    item.SubItems.Add(info.LastWriteTime.ToString());

                    item.Tag = file;

                    listViewFiles.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Access denied.");
            }
            catch (IOException)
            {
                MessageBox.Show("Cannot access this folder.");
            }
        }

        // 5. Select folder from TreeView
        private void treeViewFolders_AfterSelect(
            object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag == null)
                return;

            string path = e.Node.Tag.ToString();

            pathHistory.Clear();

            DisplayContents(path);
        }

        // 6. Open selected file or folder
        private void listViewFiles_DoubleClick(
            object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0)
                return;

            string path =
                listViewFiles.SelectedItems[0].Tag.ToString();

            if (Directory.Exists(path))
            {
                pathHistory.Push(currentPath);
                DisplayContents(path);
            }
            else if (File.Exists(path))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = path,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot open file: " + ex.Message);
                }
            }
        }

        // 7. Back button
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (pathHistory.Count > 0)
            {
                string previousPath = pathHistory.Pop();
                DisplayContents(previousPath);
            }
        }

        // 8. Up button
        private void btnUp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPath))
                return;

            DirectoryInfo parent = Directory.GetParent(currentPath);

            if (parent != null)
            {
                pathHistory.Push(currentPath);
                DisplayContents(parent.FullName);
            }
        }

        // 9. Refresh button
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentPath))
            {
                DisplayContents(currentPath);
            }
            else
            {
                LoadDrives();
            }
        }

        // 10. Display selected item details
        private void DisplayDetails(string path)
        {
            if (File.Exists(path))
            {
                FileInfo info = new FileInfo(path);

                lblNameValue.Text = info.Name;
                lblTypeValue.Text = info.Extension;
                lblSizeValue.Text = info.Length.ToString();
                lblPathValue.Text = info.FullName;
                lblCreatedValue.Text = info.CreationTime.ToString();
                lblModifiedValue.Text = info.LastWriteTime.ToString();
                lblSelectedItemValue.Text = "File";
            }
            else if (Directory.Exists(path))
            {
                DirectoryInfo info = new DirectoryInfo(path);

                lblNameValue.Text = info.Name;
                lblTypeValue.Text = "Folder";
                lblSizeValue.Text = "-";
                lblPathValue.Text = info.FullName;
                lblCreatedValue.Text = info.CreationTime.ToString();
                lblModifiedValue.Text = info.LastWriteTime.ToString();
                lblSelectedItemValue.Text = "Folder";
            }
        }

        // 11. Update details when selecting an item
        private void listViewFiles_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count > 0)
            {
                string path =
                    listViewFiles.SelectedItems[0].Tag.ToString();

                DisplayDetails(path);
            }
        }

        // Existing Designer event handlers
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void splitContainer1_SplitterMoved(
            object sender, SplitterEventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void listViewFiles_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
