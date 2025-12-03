using System;
using System.Collections.Specialized;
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

        public MainForm()
        {
            InitializeComponent();
            this.Load += (_, __) => AutoSizeColumn();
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

        // Drag & drop (internal + external)

        private void listViewFiles_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            var items = listViewFiles.SelectedItems.Cast<ListViewItem>().ToArray();
            var paths = new StringCollection();

            foreach (var item in items)
            {
                if (item.Tag is string p)
                    paths.Add(p);
            }

            if (paths.Count == 0) return;

            var data = new DataObject();
            data.SetData(ReorderFormat, items);   // internal move
            data.SetFileDropList(paths);          // external drop

            DoDragDrop(data, DragDropEffects.Move | DragDropEffects.Copy);
        }

        private void listViewFiles_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(ReorderFormat))
                e.Effect = DragDropEffects.Move;
            else if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void listViewFiles_DragOver(object sender, DragEventArgs e) =>
            listViewFiles_DragEnter(sender, e);

        private void listViewFiles_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(ReorderFormat))
            {
                PerformInternalReorder(e);
                return;
            }

            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null)
                    AddFiles(files);
            }
        }

        private void PerformInternalReorder(DragEventArgs e)
        {
            var dragged = e.Data.GetData(ReorderFormat) as ListViewItem[];
            if (dragged == null || dragged.Length == 0) return;

            var pt = listViewFiles.PointToClient(new Point(e.X, e.Y));
            var target = listViewFiles.GetItemAt(pt.X, pt.Y);

            int insertIndex = target != null ? target.Index : listViewFiles.Items.Count;

            // Adjust index for items coming from before the insertion point
            var oldIndices = dragged.Select(i => i.Index).OrderBy(i => i).ToArray();
            foreach (int idx in oldIndices)
                if (idx < insertIndex) insertIndex--;

            listViewFiles.BeginUpdate();

            foreach (var item in dragged)
                listViewFiles.Items.Remove(item);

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
            if (e.KeyCode != Keys.Delete) return;

            listViewFiles.BeginUpdate();
            foreach (var item in listViewFiles.SelectedItems.Cast<ListViewItem>().ToArray())
                listViewFiles.Items.Remove(item);
            listViewFiles.EndUpdate();
        }

        // Checkbox

        private void checkBoxShowFullPath_CheckedChanged(object sender, EventArgs e)
        {
            showFullPath = checkBoxShowFullPath.Checked;
            UpdateAllItemTexts();
        }

        // Sorting buttons

        private void buttonSortNameAsc_Click(object sender, EventArgs e) =>
            SortByName(ascending: true);

        private void buttonSortNameDesc_Click(object sender, EventArgs e) =>
            SortByName(ascending: false);

        private void buttonSortDateAsc_Click(object sender, EventArgs e) =>
            SortByDate(ascending: true);

        private void buttonSortDateDesc_Click(object sender, EventArgs e) =>
            SortByDate(ascending: false);

        private void SortByName(bool ascending)
        {
            var items = ascending
                ? listViewFiles.Items
                    .Cast<ListViewItem>()
                    .OrderBy(i => Path.GetFileName(i.Tag as string ?? string.Empty),
                             StringComparer.CurrentCultureIgnoreCase)
                : listViewFiles.Items
                    .Cast<ListViewItem>()
                    .OrderByDescending(i => Path.GetFileName(i.Tag as string ?? string.Empty),
                                       StringComparer.CurrentCultureIgnoreCase);

            ApplySorted(items);
        }

        private void SortByDate(bool ascending)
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

            var items = ascending
                ? listViewFiles.Items
                    .Cast<ListViewItem>()
                    .OrderBy(getTime)
                    .ThenBy(i => Path.GetFileName(i.Tag as string ?? string.Empty),
                            StringComparer.CurrentCultureIgnoreCase)
                : listViewFiles.Items
                    .Cast<ListViewItem>()
                    .OrderByDescending(getTime)
                    .ThenByDescending(i => Path.GetFileName(i.Tag as string ?? string.Empty),
                                      StringComparer.CurrentCultureIgnoreCase);

            ApplySorted(items);
        }

        private void ApplySorted(IEnumerable<ListViewItem> sorted)
        {
            // IMPORTANT: materialize BEFORE clearing the ListView,
            // otherwise the deferred LINQ query will see an empty collection.
            var array = sorted.ToArray();

            listViewFiles.BeginUpdate();
            listViewFiles.Items.Clear();
            listViewFiles.Items.AddRange(array);
            AutoSizeColumn();
            listViewFiles.EndUpdate();
        }
    }
}
