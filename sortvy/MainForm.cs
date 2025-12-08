using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FileOrderer
{
    public partial class MainForm : Form
    {
        private const string ReorderFormat = "FileOrderer-ReorderItems";
        private bool showFullPath = false;

        // Holds the items for the current internal drag (per process)
        private static ListViewItem[]? _draggedItems;

        // Files passed on the command line
        private readonly string[]? _startupFiles;

        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
        }

        public MainForm(string[]? startupFiles) : this()
        {
            _startupFiles = startupFiles;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            AutoSizeColumn();

            if (_startupFiles != null && _startupFiles.Length > 0)
            {
                AddFiles(_startupFiles);
            }
        }

        // Column sizing

        private void AutoSizeColumn()
        {
            if (listViewFiles.Columns.Count > 0)
                listViewFiles.Columns[0].Width = -2;
        }

        // Display text helper

        private string GetDisplayText(string path) =>
            showFullPath ? path : Path.GetFileName(path);

        private void UpdateAllItemTexts()
        {
            listViewFiles.BeginUpdate();
            foreach (ListViewItem item in listViewFiles.Items)
            {
                if (item.Tag is string p)
                    item.Text = GetDisplayText(p);
            }
            AutoSizeColumn();
            listViewFiles.EndUpdate();
        }

        // Drag & drop (internal + external, including between instances)

        private void listViewFiles_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            // Store dragged items in a static field in this process
            _draggedItems = listViewFiles.SelectedItems.Cast<ListViewItem>().ToArray();

            var paths = new StringCollection();
            foreach (var item in _draggedItems)
            {
                if (item.Tag is string p)
                    paths.Add(p);
            }

            if (paths.Count == 0)
            {
                _draggedItems = null;
                return;
            }

            var data = new DataObject();

            // Marker for internal reordering within this process
            data.SetData(ReorderFormat, true);

            // External drop still uses FileDrop (other apps / other sortvy instance)
            data.SetFileDropList(paths);

            DoDragDrop(data, DragDropEffects.Move | DragDropEffects.Copy);
        }

        private void listViewFiles_DragEnter(object sender, DragEventArgs e)
        {
            // Internal drag in this process
            if (e.Data.GetDataPresent(ReorderFormat) && _draggedItems != null)
            {
                e.Effect = DragDropEffects.Move;
            }
            // External FileDrop (Explorer or another sortvy process)
            else if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void listViewFiles_DragOver(object sender, DragEventArgs e) =>
            listViewFiles_DragEnter(sender, e);

        private void listViewFiles_DragDrop(object sender, DragEventArgs e)
        {
            // Internal reordering (only if we actually have dragged items in this process)
            if (e.Data.GetDataPresent(ReorderFormat) && _draggedItems != null)
            {
                PerformInternalReorder(e, _draggedItems);
                _draggedItems = null;
                return;
            }

            // External files dragged in (Explorer, or another sortvy instance via FileDrop)
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null)
                    AddFiles(files);
            }

            // Clear internal state in any case
            _draggedItems = null;
        }

        private void PerformInternalReorder(DragEventArgs e, ListViewItem[] dragged)
        {
            if (dragged == null || dragged.Length == 0) return;

            var pt = listViewFiles.PointToClient(new Point(e.X, e.Y));
            var target = listViewFiles.GetItemAt(pt.X, pt.Y);

            int insertIndex = target != null ? target.Index : listViewFiles.Items.Count;

            // Adjust index for items coming from before the insertion point
            var oldIndices = dragged.Select(i => i.Index).OrderBy(i => i).ToArray();
            foreach (int idx in oldIndices)
            {
                if (idx < insertIndex)
                    insertIndex--;
            }

            listViewFiles.BeginUpdate();

            // Remove the dragged items first
            foreach (var item in dragged)
                listViewFiles.Items.Remove(item);

            // Clamp insertIndex to valid range [0, Count]
            if (insertIndex < 0)
                insertIndex = 0;
            if (insertIndex > listViewFiles.Items.Count)
                insertIndex = listViewFiles.Items.Count;

            // Insert the dragged items at the (clamped) index
            for (int i = 0; i < dragged.Length; i++)
                listViewFiles.Items.Insert(insertIndex + i, dragged[i]);

            listViewFiles.EndUpdate();
        }

        private void AddFiles(string[] files)
        {
            listViewFiles.BeginUpdate();

            foreach (var path in files)
            {
                if (!File.Exists(path)) continue;

                bool exists = listViewFiles.Items
                    .Cast<ListViewItem>()
                    .Any(i => string.Equals(i.Tag as string, path, StringComparison.OrdinalIgnoreCase));

                if (exists) continue;

                var item = new ListViewItem(GetDisplayText(path))
                {
                    Tag = path
                };
                listViewFiles.Items.Add(item);
            }

            AutoSizeColumn();
            listViewFiles.EndUpdate();
        }

        private void listViewFiles_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl+A: select all
            if (e.Control && e.KeyCode == Keys.A)
            {
                listViewFiles.BeginUpdate();
                try
                {
                    foreach (ListViewItem item in listViewFiles.Items)
                        item.Selected = true;
                }
                finally
                {
                    listViewFiles.EndUpdate();
                }

                e.Handled = true;
                return;
            }

            // Delete: remove selected
            if (e.KeyCode == Keys.Delete)
            {
                RemoveSelectedItems();
                e.Handled = true;
            }
        }

        // Ensure right-click selects the item under cursor (Explorer-like)

        private void listViewFiles_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            var item = listViewFiles.GetItemAt(e.X, e.Y);
            if (item != null && !item.Selected)
            {
                listViewFiles.SelectedItems.Clear();
                item.Selected = true;
                item.Focused = true;
            }
        }

        // Checkbox

        private void checkBoxShowFullPath_CheckedChanged(object sender, EventArgs e)
        {
            showFullPath = checkBoxShowFullPath.Checked;
            UpdateAllItemTexts();
        }

        // Sorting / reverse / clear buttons

        private void buttonSortNameAsc_Click(object sender, EventArgs e) =>
            SortByName();

        private void buttonSortDateAsc_Click(object sender, EventArgs e) =>
            SortByDate();

        private void buttonReverse_Click(object sender, EventArgs e) =>
            ReverseCurrentOrder();

        private void buttonClear_Click(object sender, EventArgs e)
        {
            listViewFiles.BeginUpdate();
            listViewFiles.Items.Clear();
            listViewFiles.EndUpdate();
        }

        private void SortByName()
        {
            var items = listViewFiles.Items
                .Cast<ListViewItem>()
                .OrderBy(i => Path.GetFileName(i.Tag as string ?? string.Empty),
                         StringComparer.CurrentCultureIgnoreCase);

            ApplySorted(items);
        }

        private void SortByDate()
        {
            Func<ListViewItem, DateTime> getTime = i =>
            {
                var p = i.Tag as string;
                try
                {
                    return !string.IsNullOrEmpty(p) && File.Exists(p)
                        ? File.GetLastWriteTime(p)
                        : DateTime.MinValue;
                }
                catch
                {
                    return DateTime.MinValue;
                }
            };

            var items = listViewFiles.Items
                .Cast<ListViewItem>()
                .OrderBy(getTime)
                .ThenBy(i => Path.GetFileName(i.Tag as string ?? string.Empty),
                        StringComparer.CurrentCultureIgnoreCase);

            ApplySorted(items);
        }

        private void ReverseCurrentOrder()
        {
            var items = listViewFiles.Items
                .Cast<ListViewItem>()
                .Reverse();

            ApplySorted(items);
        }

        private void ApplySorted(IEnumerable<ListViewItem> sorted)
        {
            var array = sorted.ToArray();

            listViewFiles.BeginUpdate();
            listViewFiles.Items.Clear();
            listViewFiles.Items.AddRange(array);
            AutoSizeColumn();
            listViewFiles.EndUpdate();
        }

        // Context menu helpers

        private ListViewItem? GetFirstSelectedItem()
        {
            if (listViewFiles.SelectedItems.Count == 0) return null;
            return listViewFiles.SelectedItems[0];
        }

        private string? GetFirstSelectedPath()
        {
            var item = GetFirstSelectedItem();
            if (item?.Tag is string p && !string.IsNullOrWhiteSpace(p))
                return p;
            return null;
        }

        private void RemoveSelectedItems()
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            listViewFiles.BeginUpdate();
            try
            {
                foreach (ListViewItem item in listViewFiles.SelectedItems.Cast<ListViewItem>().ToArray())
                    listViewFiles.Items.Remove(item);
            }
            finally
            {
                listViewFiles.EndUpdate();
            }
        }

        private void contextMenuFiles_Opening(object sender, CancelEventArgs e)
        {
            // If nothing selected, do not show the menu
            if (listViewFiles.SelectedItems.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            var path = GetFirstSelectedPath();
            // Removing from list does not require a valid path
            menuRemove.Enabled = listViewFiles.SelectedItems.Count > 0;

            if (path == null)
            {
                // No file path; disable file-based actions
                menuOpenFile.Enabled = false;
                menuOpenFolder.Enabled = false;
                menuCopyPath.Enabled = false;
                return;
            }

            bool exists = File.Exists(path);
            menuOpenFile.Enabled = exists;
            menuOpenFolder.Enabled = exists || Directory.Exists(Path.GetDirectoryName(path) ?? "");
            menuCopyPath.Enabled = true;
        }

        private void menuRemove_Click(object sender, EventArgs e)
        {
            RemoveSelectedItems();
        }

        private void menuOpenFile_Click(object sender, EventArgs e)
        {
            var path = GetFirstSelectedPath();
            if (path == null || !File.Exists(path)) return;

            try
            {
                Process.Start(new ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });
            }
            catch
            {
                // ignore
            }
        }

        private void menuOpenFolder_Click(object sender, EventArgs e)
        {
            var path = GetFirstSelectedPath();
            if (path == null) return;

            var dir = Path.GetDirectoryName(path);
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;

            try
            {
                // Open Explorer with the file selected
                Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{path}\"")
                {
                    UseShellExecute = true
                });
            }
            catch
            {
                try
                {
                    Process.Start(new ProcessStartInfo(dir)
                    {
                        UseShellExecute = true
                    });
                }
                catch
                {
                }
            }
        }

        private void menuCopyPath_Click(object sender, EventArgs e)
        {
            var path = GetFirstSelectedPath();
            if (path == null) return;

            try
            {
                Clipboard.SetText(path);
            }
            catch
            {
                // ignore
            }
        }
    }
}
