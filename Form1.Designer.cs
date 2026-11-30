namespace Os_project1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new FlowLayoutPanel();
            btnBack = new Button();
            btnUp = new Button();
            btnRefresh = new Button();
            txtPath = new TextBox();
            splitContainerMain = new SplitContainer();
            treeViewFolders = new TreeView();
            listViewFiles = new ListView();
            colName = new ColumnHeader();
            colType = new ColumnHeader();
            colSize = new ColumnHeader();
            colModified = new ColumnHeader();
            grpFileDetails = new GroupBox();
            lblSelectedItemValue = new Label();
            lblModifiedValue = new Label();
            lblCreatedValue = new Label();
            lblPathValue = new Label();
            lblSelectedItem = new Label();
            lblModified = new Label();
            lblCreated = new Label();
            lblPath = new Label();
            lblSizeValue = new Label();
            lblTypeValue = new Label();
            lblNameValue = new Label();
            lblSize = new Label();
            lblType = new Label();
            lblName = new Label();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
            splitContainerMain.Panel1.SuspendLayout();
            splitContainerMain.Panel2.SuspendLayout();
            splitContainerMain.SuspendLayout();
            grpFileDetails.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnBack);
            panelTop.Controls.Add(btnUp);
            panelTop.Controls.Add(btnRefresh);
            panelTop.Controls.Add(txtPath);
            panelTop.Location = new Point(12, 30);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(859, 44);
            panelTop.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(3, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // btnUp
            // 
            btnUp.Location = new Point(103, 3);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(94, 29);
            btnUp.TabIndex = 1;
            btnUp.Text = "Up";
            btnUp.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(203, 3);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // txtPath
            // 
            txtPath.Location = new Point(303, 3);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(497, 27);
            txtPath.TabIndex = 3;
            // 
            // splitContainerMain
            // 
            splitContainerMain.Location = new Point(15, 80);
            splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            splitContainerMain.Panel1.Controls.Add(treeViewFolders);
            // 
            // splitContainerMain.Panel2
            // 
            splitContainerMain.Panel2.Controls.Add(listViewFiles);
            splitContainerMain.Size = new Size(856, 392);
            splitContainerMain.SplitterDistance = 400;
            splitContainerMain.TabIndex = 1;
            splitContainerMain.SplitterMoved += splitContainer1_SplitterMoved;
            // 
            // treeViewFolders
            // 
            treeViewFolders.Dock = DockStyle.Fill;
            treeViewFolders.FullRowSelect = true;
            treeViewFolders.HideSelection = false;
            treeViewFolders.Location = new Point(0, 0);
            treeViewFolders.Name = "treeViewFolders";
            treeViewFolders.Size = new Size(400, 392);
            treeViewFolders.TabIndex = 0;
            // 
            // listViewFiles
            // 
            listViewFiles.Columns.AddRange(new ColumnHeader[] { colName, colType, colSize, colModified });
            listViewFiles.Dock = DockStyle.Fill;
            listViewFiles.FullRowSelect = true;
            listViewFiles.GridLines = true;
            listViewFiles.Location = new Point(0, 0);
            listViewFiles.MultiSelect = false;
            listViewFiles.Name = "listViewFiles";
            listViewFiles.Size = new Size(452, 392);
            listViewFiles.TabIndex = 0;
            listViewFiles.UseCompatibleStateImageBehavior = false;
            listViewFiles.View = View.Details;
            listViewFiles.SelectedIndexChanged += listViewFiles_SelectedIndexChanged_1;
            // 
            // colName
            // 
            colName.Text = "Name";
            colName.Width = 180;
            // 
            // colType
            // 
            colType.Text = "Type";
            colType.Width = 100;
            // 
            // colSize
            // 
            colSize.Text = "Size";
            colSize.Width = 100;
            // 
            // colModified
            // 
            colModified.Text = "Data Modified";
            colModified.Width = 150;
            // 
            // grpFileDetails
            // 
            grpFileDetails.Controls.Add(lblSelectedItemValue);
            grpFileDetails.Controls.Add(lblModifiedValue);
            grpFileDetails.Controls.Add(lblCreatedValue);
            grpFileDetails.Controls.Add(lblPathValue);
            grpFileDetails.Controls.Add(lblSelectedItem);
            grpFileDetails.Controls.Add(lblModified);
            grpFileDetails.Controls.Add(lblCreated);
            grpFileDetails.Controls.Add(lblPath);
            grpFileDetails.Controls.Add(lblSizeValue);
            grpFileDetails.Controls.Add(lblTypeValue);
            grpFileDetails.Controls.Add(lblNameValue);
            grpFileDetails.Controls.Add(lblSize);
            grpFileDetails.Controls.Add(lblType);
            grpFileDetails.Controls.Add(lblName);
            grpFileDetails.Location = new Point(18, 500);
            grpFileDetails.Name = "grpFileDetails";
            grpFileDetails.Size = new Size(816, 125);
            grpFileDetails.TabIndex = 2;
            grpFileDetails.TabStop = false;
            grpFileDetails.Text = "File Details";
            // 
            // lblSelectedItemValue
            // 
            lblSelectedItemValue.AutoSize = true;
            lblSelectedItemValue.Location = new Point(502, 99);
            lblSelectedItemValue.Name = "lblSelectedItemValue";
            lblSelectedItemValue.Size = new Size(15, 20);
            lblSelectedItemValue.TabIndex = 14;
            lblSelectedItemValue.Text = "-";
            // 
            // lblModifiedValue
            // 
            lblModifiedValue.AutoSize = true;
            lblModifiedValue.Location = new Point(502, 70);
            lblModifiedValue.Name = "lblModifiedValue";
            lblModifiedValue.Size = new Size(15, 20);
            lblModifiedValue.TabIndex = 13;
            lblModifiedValue.Text = "-";
            // 
            // lblCreatedValue
            // 
            lblCreatedValue.AutoSize = true;
            lblCreatedValue.Location = new Point(502, 45);
            lblCreatedValue.Name = "lblCreatedValue";
            lblCreatedValue.Size = new Size(15, 20);
            lblCreatedValue.TabIndex = 12;
            lblCreatedValue.Text = "-";
            // 
            // lblPathValue
            // 
            lblPathValue.AutoSize = true;
            lblPathValue.Location = new Point(502, 14);
            lblPathValue.Name = "lblPathValue";
            lblPathValue.Size = new Size(15, 20);
            lblPathValue.TabIndex = 11;
            lblPathValue.Text = "-";
            // 
            // lblSelectedItem
            // 
            lblSelectedItem.AutoSize = true;
            lblSelectedItem.Location = new Point(378, 99);
            lblSelectedItem.Name = "lblSelectedItem";
            lblSelectedItem.Size = new Size(111, 20);
            lblSelectedItem.TabIndex = 10;
            lblSelectedItem.Text = "Selected Item : ";
            // 
            // lblModified
            // 
            lblModified.AutoSize = true;
            lblModified.Location = new Point(378, 70);
            lblModified.Name = "lblModified";
            lblModified.Size = new Size(70, 20);
            lblModified.TabIndex = 9;
            lblModified.Text = "Modified";
            // 
            // lblCreated
            // 
            lblCreated.AutoSize = true;
            lblCreated.Location = new Point(378, 45);
            lblCreated.Name = "lblCreated";
            lblCreated.Size = new Size(68, 20);
            lblCreated.TabIndex = 8;
            lblCreated.Text = "Created :";
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Location = new Point(378, 14);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(44, 20);
            lblPath.TabIndex = 7;
            lblPath.Text = "Path :";
            // 
            // lblSizeValue
            // 
            lblSizeValue.AutoSize = true;
            lblSizeValue.Location = new Point(209, 99);
            lblSizeValue.Name = "lblSizeValue";
            lblSizeValue.Size = new Size(15, 20);
            lblSizeValue.TabIndex = 6;
            lblSizeValue.Text = "-";
            // 
            // lblTypeValue
            // 
            lblTypeValue.AutoSize = true;
            lblTypeValue.Location = new Point(209, 57);
            lblTypeValue.Name = "lblTypeValue";
            lblTypeValue.Size = new Size(15, 20);
            lblTypeValue.TabIndex = 5;
            lblTypeValue.Text = "-";
            // 
            // lblNameValue
            // 
            lblNameValue.AutoSize = true;
            lblNameValue.Location = new Point(209, 14);
            lblNameValue.Name = "lblNameValue";
            lblNameValue.Size = new Size(15, 20);
            lblNameValue.TabIndex = 4;
            lblNameValue.Text = "-";
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(136, 102);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(43, 20);
            lblSize.TabIndex = 3;
            lblSize.Text = "Size :";
            lblSize.Click += label3_Click;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(136, 57);
            lblType.Name = "lblType";
            lblType.Size = new Size(47, 20);
            lblType.TabIndex = 2;
            lblType.Text = "Type :";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(136, 14);
            lblName.Name = "lblName";
            lblName.Size = new Size(56, 20);
            lblName.TabIndex = 1;
            lblName.Text = "Name :";
            lblName.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(895, 670);
            Controls.Add(grpFileDetails);
            Controls.Add(splitContainerMain);
            Controls.Add(panelTop);
            Name = "Form1";
            Text = "Form1";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            splitContainerMain.Panel1.ResumeLayout(false);
            splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
            splitContainerMain.ResumeLayout(false);
            grpFileDetails.ResumeLayout(false);
            grpFileDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel panelTop;
        private Button btnBack;
        private Button btnUp;
        private Button btnRefresh;
        private TextBox txtPath;
        private SplitContainer splitContainerMain;
        private TreeView treeViewFolders;
        private ListView listViewFiles;
        private GroupBox grpFileDetails;
        private Label lblName;
        private Label lblSize;
        private Label lblType;
        private Label lblSelectedItemValue;
        private Label lblModifiedValue;
        private Label lblCreatedValue;
        private Label lblPathValue;
        private Label lblSelectedItem;
        private Label lblModified;
        private Label lblCreated;
        private Label lblPath;
        private Label lblSizeValue;
        private Label lblTypeValue;
        private Label lblNameValue;
        private ColumnHeader colName;
        private ColumnHeader colType;
        private ColumnHeader colSize;
        private ColumnHeader colModified;
    }
}
