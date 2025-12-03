namespace FileOrderer
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListView listViewFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button buttonSortNameAsc;
        private System.Windows.Forms.Button buttonSortNameDesc;
        private System.Windows.Forms.Button buttonSortDateAsc;
        private System.Windows.Forms.Button buttonSortDateDesc;
        private System.Windows.Forms.CheckBox checkBoxShowFullPath;
        private System.Windows.Forms.ContextMenuStrip contextMenuFiles;
        private System.Windows.Forms.ToolStripMenuItem menuOpenFile;
        private System.Windows.Forms.ToolStripMenuItem menuOpenFolder;
        private System.Windows.Forms.ToolStripMenuItem menuCopyPath;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.listViewFiles = new System.Windows.Forms.ListView();
            this.columnHeaderName = new System.Windows.Forms.ColumnHeader();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.buttonSortDateDesc = new System.Windows.Forms.Button();
            this.buttonSortDateAsc = new System.Windows.Forms.Button();
            this.buttonSortNameDesc = new System.Windows.Forms.Button();
            this.buttonSortNameAsc = new System.Windows.Forms.Button();
            this.checkBoxShowFullPath = new System.Windows.Forms.CheckBox();
            this.contextMenuFiles = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuOpenFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpenFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.panelBottom.SuspendLayout();
            this.contextMenuFiles.SuspendLayout();
            this.SuspendLayout();
            // 
            // listViewFiles
            // 
            this.listViewFiles.AllowDrop = true;
            this.listViewFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderName});
            this.listViewFiles.ContextMenuStrip = this.contextMenuFiles;
            this.listViewFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewFiles.FullRowSelect = true;
            this.listViewFiles.HideSelection = false;
            this.listViewFiles.Location = new System.Drawing.Point(0, 0);
            this.listViewFiles.MultiSelect = true;
            this.listViewFiles.Name = "listViewFiles";
            this.listViewFiles.Size = new System.Drawing.Size(800, 415);
            this.listViewFiles.TabIndex = 0;
            this.listViewFiles.UseCompatibleStateImageBehavior = false;
            this.listViewFiles.View = System.Windows.Forms.View.Details;
            this.listViewFiles.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.listViewFiles_ItemDrag);
            this.listViewFiles.DragDrop += new System.Windows.Forms.DragEventHandler(this.listViewFiles_DragDrop);
            this.listViewFiles.DragEnter += new System.Windows.Forms.DragEventHandler(this.listViewFiles_DragEnter);
            this.listViewFiles.DragOver += new System.Windows.Forms.DragEventHandler(this.listViewFiles_DragOver);
            this.listViewFiles.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listViewFiles_KeyDown);
            this.listViewFiles.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listViewFiles_MouseDown);
            // 
            // columnHeaderName
            // 
            this.columnHeaderName.Text = "File";
            this.columnHeaderName.Width = 760;
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.buttonSortDateDesc);
            this.panelBottom.Controls.Add(this.buttonSortDateAsc);
            this.panelBottom.Controls.Add(this.buttonSortNameDesc);
            this.panelBottom.Controls.Add(this.buttonSortNameAsc);
            this.panelBottom.Controls.Add(this.checkBoxShowFullPath);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 415);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(800, 35);
            this.panelBottom.TabIndex = 1;
            // 
            // buttonSortDateDesc
            // 
            this.buttonSortDateDesc.Location = new System.Drawing.Point(386, 6);
            this.buttonSortDateDesc.Name = "buttonSortDateDesc";
            this.buttonSortDateDesc.Size = new System.Drawing.Size(132, 23);
            this.buttonSortDateDesc.TabIndex = 4;
            this.buttonSortDateDesc.Text = "Date (new→old)";
            this.buttonSortDateDesc.UseVisualStyleBackColor = true;
            this.buttonSortDateDesc.Click += new System.EventHandler(this.buttonSortDateDesc_Click);
            // 
            // buttonSortDateAsc
            // 
            this.buttonSortDateAsc.Location = new System.Drawing.Point(248, 6);
            this.buttonSortDateAsc.Name = "buttonSortDateAsc";
            this.buttonSortDateAsc.Size = new System.Drawing.Size(132, 23);
            this.buttonSortDateAsc.TabIndex = 3;
            this.buttonSortDateAsc.Text = "Date (old→new)";
            this.buttonSortDateAsc.UseVisualStyleBackColor = true;
            this.buttonSortDateAsc.Click += new System.EventHandler(this.buttonSortDateAsc_Click);
            // 
            // buttonSortNameDesc
            // 
            this.buttonSortNameDesc.Location = new System.Drawing.Point(130, 6);
            this.buttonSortNameDesc.Name = "buttonSortNameDesc";
            this.buttonSortNameDesc.Size = new System.Drawing.Size(112, 23);
            this.buttonSortNameDesc.TabIndex = 2;
            this.buttonSortNameDesc.Text = "Name (Z→A)";
            this.buttonSortNameDesc.UseVisualStyleBackColor = true;
            this.buttonSortNameDesc.Click += new System.EventHandler(this.buttonSortNameDesc_Click);
            // 
            // buttonSortNameAsc
            // 
            this.buttonSortNameAsc.Location = new System.Drawing.Point(12, 6);
            this.buttonSortNameAsc.Name = "buttonSortNameAsc";
            this.buttonSortNameAsc.Size = new System.Drawing.Size(112, 23);
            this.buttonSortNameAsc.TabIndex = 1;
            this.buttonSortNameAsc.Text = "Name (A→Z)";
            this.buttonSortNameAsc.UseVisualStyleBackColor = true;
            this.buttonSortNameAsc.Click += new System.EventHandler(this.buttonSortNameAsc_Click);
            // 
            // checkBoxShowFullPath
            // 
            this.checkBoxShowFullPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBoxShowFullPath.AutoSize = true;
            this.checkBoxShowFullPath.Location = new System.Drawing.Point(682, 10);
            this.checkBoxShowFullPath.Name = "checkBoxShowFullPath";
            this.checkBoxShowFullPath.Size = new System.Drawing.Size(94, 19);
            this.checkBoxShowFullPath.TabIndex = 0;
            this.checkBoxShowFullPath.Text = "Show full path";
            this.checkBoxShowFullPath.UseVisualStyleBackColor = true;
            this.checkBoxShowFullPath.CheckedChanged += new System.EventHandler(this.checkBoxShowFullPath_CheckedChanged);
            // 
            // contextMenuFiles
            // 
            this.contextMenuFiles.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOpenFile,
            this.menuOpenFolder,
            this.menuCopyPath});
            this.contextMenuFiles.Name = "contextMenuFiles";
            this.contextMenuFiles.Size = new System.Drawing.Size(181, 70);
            this.contextMenuFiles.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuFiles_Opening);
            // 
            // menuOpenFile
            // 
            this.menuOpenFile.Name = "menuOpenFile";
            this.menuOpenFile.Size = new System.Drawing.Size(180, 22);
            this.menuOpenFile.Text = "Open file";
            this.menuOpenFile.Click += new System.EventHandler(this.menuOpenFile_Click);
            // 
            // menuOpenFolder
            // 
            this.menuOpenFolder.Name = "menuOpenFolder";
            this.menuOpenFolder.Size = new System.Drawing.Size(180, 22);
            this.menuOpenFolder.Text = "Open containing folder";
            this.menuOpenFolder.Click += new System.EventHandler(this.menuOpenFolder_Click);
            // 
            // menuCopyPath
            // 
            this.menuCopyPath.Name = "menuCopyPath";
            this.menuCopyPath.Size = new System.Drawing.Size(180, 22);
            this.menuCopyPath.Text = "Copy full path";
            this.menuCopyPath.Click += new System.EventHandler(this.menuCopyPath_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.listViewFiles);
            this.Controls.Add(this.panelBottom);
            this.Name = "MainForm";
            this.Text = "File Orderer";
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.contextMenuFiles.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
