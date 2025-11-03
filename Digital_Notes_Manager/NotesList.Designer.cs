namespace Digital_Notes_Manager
{
    partial class NotesList
    {
        private System.ComponentModel.IContainer components = null;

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
            components = new System.ComponentModel.Container();
            mainMenuStrip = new MenuStrip();
            fileMenu = new ToolStripMenuItem();
            fileNewNoteMenuItem = new ToolStripMenuItem();
            fileSaveMenuItem = new ToolStripMenuItem();
            fileOpenNoteMenuItem = new ToolStripMenuItem();
            fileExportAsMenuItem = new ToolStripMenuItem();
            exportAsPdfMenuItem = new ToolStripMenuItem();
            exportAsWordMenuItem = new ToolStripMenuItem();
            exportAsTextMenuItem = new ToolStripMenuItem();
            exportAsJsonMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            listViewMenuItem = new ToolStripMenuItem();
            gridViewMenuItem = new ToolStripMenuItem();
            windowMenu = new ToolStripMenuItem();
            viewMenuItem = new ToolStripMenuItem();
            titleOnlyMenuItem = new ToolStripMenuItem();
            overviewMenuItem = new ToolStripMenuItem();
            complexMenuItem = new ToolStripMenuItem();
            fullMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            sortByMenuItem = new ToolStripMenuItem();
            sortByTitleMenuItem = new ToolStripMenuItem();
            titleAscMenuItem = new ToolStripMenuItem();
            titleDescMenuItem = new ToolStripMenuItem();
            sortByCategoryMenuItem = new ToolStripMenuItem();
            categoryAscMenuItem = new ToolStripMenuItem();
            categoryDescMenuItem = new ToolStripMenuItem();
            sortByDateMenuItem = new ToolStripMenuItem();
            dateAscMenuItem = new ToolStripMenuItem();
            dateDescMenuItem = new ToolStripMenuItem();
            sortBySizeMenuItem = new ToolStripMenuItem();
            sizeAscMenuItem = new ToolStripMenuItem();
            sizeDescMenuItem = new ToolStripMenuItem();
            helpMenu = new ToolStripMenuItem();
            helpAboutMenuItem = new ToolStripMenuItem();
            toolMenuStrip = new MenuStrip();
            toolSaveMenuItem = new ToolStripMenuItem();
            toolNewMenuItem = new ToolStripMenuItem();
            toolOpenMenuItem = new ToolStripMenuItem();
            toolExportPdfMenuItem = new ToolStripMenuItem();
            toolListViewMenuItem = new ToolStripMenuItem();
            toolGridViewMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            toolSortByMenuItem = new ToolStripMenuItem();
            toolSortOrderMenuItem = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            toolTitleOnlyMenuItem = new ToolStripMenuItem();
            toolOverviewMenuItem = new ToolStripMenuItem();
            toolComplexMenuItem = new ToolStripMenuItem();
            toolFullMenuItem = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            lblSearchBy = new ToolStripLabel();
            cbSearchBy = new ToolStripComboBox();
            txtSearch = new ToolStripTextBox();
            toolSearchButton = new ToolStripMenuItem();
            mainContentPanel = new FlowLayoutPanel();
            sortInfoBar = new Panel();
            lblNotesCount = new Label();
            lblSortInfo = new Label();
            toolTip = new ToolTip(components);
            mainMenuStrip.SuspendLayout();
            toolMenuStrip.SuspendLayout();
            sortInfoBar.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuStrip
            // 
            mainMenuStrip.BackColor = Color.FromArgb(32, 34, 45);
            mainMenuStrip.Font = new Font("Segoe UI", 9F);
            mainMenuStrip.ForeColor = Color.White;
            mainMenuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, windowMenu, helpMenu });
            mainMenuStrip.Location = new Point(0, 0);
            mainMenuStrip.Name = "mainMenuStrip";
            mainMenuStrip.Padding = new Padding(5, 2, 0, 2);
            mainMenuStrip.RenderMode = ToolStripRenderMode.Professional;
            mainMenuStrip.Size = new Size(1200, 24);
            mainMenuStrip.TabIndex = 0;
            // 
            // fileMenu
            // 
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { fileNewNoteMenuItem, fileSaveMenuItem, fileOpenNoteMenuItem, fileExportAsMenuItem, toolStripSeparator1, listViewMenuItem, gridViewMenuItem });
            fileMenu.Name = "fileMenu";
            fileMenu.Size = new Size(37, 20);
            fileMenu.Text = "File";
            // 
            // fileNewNoteMenuItem
            // 
            fileNewNoteMenuItem.Name = "fileNewNoteMenuItem";
            fileNewNoteMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            fileNewNoteMenuItem.Size = new Size(175, 22);
            fileNewNoteMenuItem.Text = "New Note";
            // 
            // fileSaveMenuItem
            // 
            fileSaveMenuItem.Name = "fileSaveMenuItem";
            fileSaveMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            fileSaveMenuItem.Size = new Size(175, 22);
            fileSaveMenuItem.Text = "Save";
            // 
            // fileOpenNoteMenuItem
            // 
            fileOpenNoteMenuItem.Name = "fileOpenNoteMenuItem";
            fileOpenNoteMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            fileOpenNoteMenuItem.Size = new Size(175, 22);
            fileOpenNoteMenuItem.Text = "Open Note";
            // 
            // fileExportAsMenuItem
            // 
            fileExportAsMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exportAsPdfMenuItem, exportAsWordMenuItem, exportAsTextMenuItem, exportAsJsonMenuItem });
            fileExportAsMenuItem.Name = "fileExportAsMenuItem";
            fileExportAsMenuItem.Size = new Size(175, 22);
            fileExportAsMenuItem.Text = "Export As ►";
            // 
            // exportAsPdfMenuItem
            // 
            exportAsPdfMenuItem.Name = "exportAsPdfMenuItem";
            exportAsPdfMenuItem.Size = new Size(143, 22);
            exportAsPdfMenuItem.Text = "PDF (.pdf)";
            // 
            // exportAsWordMenuItem
            // 
            exportAsWordMenuItem.Name = "exportAsWordMenuItem";
            exportAsWordMenuItem.Size = new Size(143, 22);
            exportAsWordMenuItem.Text = "Word (.docx)";
            // 
            // exportAsTextMenuItem
            // 
            exportAsTextMenuItem.Name = "exportAsTextMenuItem";
            exportAsTextMenuItem.Size = new Size(143, 22);
            exportAsTextMenuItem.Text = "Text (.txt)";
            // 
            // exportAsJsonMenuItem
            // 
            exportAsJsonMenuItem.Name = "exportAsJsonMenuItem";
            exportAsJsonMenuItem.Size = new Size(143, 22);
            exportAsJsonMenuItem.Text = "JSON (.json)";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(172, 6);
            // 
            // listViewMenuItem
            // 
            listViewMenuItem.Checked = true;
            listViewMenuItem.CheckState = CheckState.Checked;
            listViewMenuItem.Name = "listViewMenuItem";
            listViewMenuItem.Size = new Size(175, 22);
            listViewMenuItem.Text = "List View";
            // 
            // gridViewMenuItem
            // 
            gridViewMenuItem.Name = "gridViewMenuItem";
            gridViewMenuItem.Size = new Size(175, 22);
            gridViewMenuItem.Text = "Grid View";
            // 
            // windowMenu
            // 
            windowMenu.DropDownItems.AddRange(new ToolStripItem[] { viewMenuItem, toolStripSeparator2, sortByMenuItem });
            windowMenu.Name = "windowMenu";
            windowMenu.Size = new Size(63, 20);
            windowMenu.Text = "Window";
            // 
            // viewMenuItem
            // 
            viewMenuItem.DropDownItems.AddRange(new ToolStripItem[] { titleOnlyMenuItem, overviewMenuItem, complexMenuItem, fullMenuItem });
            viewMenuItem.Name = "viewMenuItem";
            viewMenuItem.Size = new Size(124, 22);
            viewMenuItem.Text = "View ►";
            // 
            // titleOnlyMenuItem
            // 
            titleOnlyMenuItem.Name = "titleOnlyMenuItem";
            titleOnlyMenuItem.Size = new Size(124, 22);
            titleOnlyMenuItem.Text = "Title Only";
            titleOnlyMenuItem.ToolTipText = "Show Note by Title Only";
            // 
            // overviewMenuItem
            // 
            overviewMenuItem.Checked = true;
            overviewMenuItem.CheckState = CheckState.Checked;
            overviewMenuItem.Name = "overviewMenuItem";
            overviewMenuItem.Size = new Size(124, 22);
            overviewMenuItem.Text = "Overview";
            overviewMenuItem.ToolTipText = "Show Note by Title + Category";
            // 
            // complexMenuItem
            // 
            complexMenuItem.Name = "complexMenuItem";
            complexMenuItem.Size = new Size(124, 22);
            complexMenuItem.Text = "Complex";
            complexMenuItem.ToolTipText = "Overview + 1 line of Body";
            // 
            // fullMenuItem
            // 
            fullMenuItem.Name = "fullMenuItem";
            fullMenuItem.Size = new Size(124, 22);
            fullMenuItem.Text = "Full";
            fullMenuItem.ToolTipText = "Title + Category + Body with Formatting";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(121, 6);
            // 
            // sortByMenuItem
            // 
            sortByMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sortByTitleMenuItem, sortByCategoryMenuItem, sortByDateMenuItem, sortBySizeMenuItem });
            sortByMenuItem.Name = "sortByMenuItem";
            sortByMenuItem.Size = new Size(124, 22);
            sortByMenuItem.Text = "Sort By ►";
            // 
            // sortByTitleMenuItem
            // 
            sortByTitleMenuItem.DropDownItems.AddRange(new ToolStripItem[] { titleAscMenuItem, titleDescMenuItem });
            sortByTitleMenuItem.Name = "sortByTitleMenuItem";
            sortByTitleMenuItem.Size = new Size(142, 22);
            sortByTitleMenuItem.Text = "Title";
            // 
            // titleAscMenuItem
            // 
            titleAscMenuItem.Checked = true;
            titleAscMenuItem.CheckState = CheckState.Checked;
            titleAscMenuItem.Name = "titleAscMenuItem";
            titleAscMenuItem.Size = new Size(136, 22);
            titleAscMenuItem.Text = "Ascending";
            // 
            // titleDescMenuItem
            // 
            titleDescMenuItem.Name = "titleDescMenuItem";
            titleDescMenuItem.Size = new Size(136, 22);
            titleDescMenuItem.Text = "Descending";
            // 
            // sortByCategoryMenuItem
            // 
            sortByCategoryMenuItem.DropDownItems.AddRange(new ToolStripItem[] { categoryAscMenuItem, categoryDescMenuItem });
            sortByCategoryMenuItem.Name = "sortByCategoryMenuItem";
            sortByCategoryMenuItem.Size = new Size(142, 22);
            sortByCategoryMenuItem.Text = "Category";
            // 
            // categoryAscMenuItem
            // 
            categoryAscMenuItem.Name = "categoryAscMenuItem";
            categoryAscMenuItem.Size = new Size(136, 22);
            categoryAscMenuItem.Text = "Ascending";
            // 
            // categoryDescMenuItem
            // 
            categoryDescMenuItem.Name = "categoryDescMenuItem";
            categoryDescMenuItem.Size = new Size(136, 22);
            categoryDescMenuItem.Text = "Descending";
            // 
            // sortByDateMenuItem
            // 
            sortByDateMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dateAscMenuItem, dateDescMenuItem });
            sortByDateMenuItem.Name = "sortByDateMenuItem";
            sortByDateMenuItem.Size = new Size(142, 22);
            sortByDateMenuItem.Text = "Date Created";
            // 
            // dateAscMenuItem
            // 
            dateAscMenuItem.Name = "dateAscMenuItem";
            dateAscMenuItem.Size = new Size(136, 22);
            dateAscMenuItem.Text = "Ascending";
            // 
            // dateDescMenuItem
            // 
            dateDescMenuItem.Name = "dateDescMenuItem";
            dateDescMenuItem.Size = new Size(136, 22);
            dateDescMenuItem.Text = "Descending";
            // 
            // sortBySizeMenuItem
            // 
            sortBySizeMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sizeAscMenuItem, sizeDescMenuItem });
            sortBySizeMenuItem.Name = "sortBySizeMenuItem";
            sortBySizeMenuItem.Size = new Size(142, 22);
            sortBySizeMenuItem.Text = "Content Size";
            // 
            // sizeAscMenuItem
            // 
            sizeAscMenuItem.Name = "sizeAscMenuItem";
            sizeAscMenuItem.Size = new Size(136, 22);
            sizeAscMenuItem.Text = "Ascending";
            // 
            // sizeDescMenuItem
            // 
            sizeDescMenuItem.Name = "sizeDescMenuItem";
            sizeDescMenuItem.Size = new Size(136, 22);
            sizeDescMenuItem.Text = "Descending";
            // 
            // helpMenu
            // 
            helpMenu.DropDownItems.AddRange(new ToolStripItem[] { helpAboutMenuItem });
            helpMenu.Name = "helpMenu";
            helpMenu.Size = new Size(44, 20);
            helpMenu.Text = "Help";
            // 
            // helpAboutMenuItem
            // 
            helpAboutMenuItem.Name = "helpAboutMenuItem";
            helpAboutMenuItem.Size = new Size(107, 22);
            helpAboutMenuItem.Text = "About";
            // 
            // toolMenuStrip
            // 
            toolMenuStrip.BackColor = Color.FromArgb(32, 34, 45);
            toolMenuStrip.Font = new Font("Segoe UI", 9F);
            toolMenuStrip.ForeColor = Color.White;
            toolMenuStrip.ImageScalingSize = new Size(32, 32);
            toolMenuStrip.Items.AddRange(new ToolStripItem[] { toolSaveMenuItem, toolNewMenuItem, toolOpenMenuItem, toolExportPdfMenuItem, toolListViewMenuItem, toolGridViewMenuItem, toolStripSeparator3, toolSortByMenuItem, toolSortOrderMenuItem, toolStripSeparator4, toolTitleOnlyMenuItem, toolOverviewMenuItem, toolComplexMenuItem, toolFullMenuItem, toolStripSeparator5, lblSearchBy, cbSearchBy, txtSearch, toolSearchButton });
            toolMenuStrip.Location = new Point(0, 24);
            toolMenuStrip.Name = "toolMenuStrip";
            toolMenuStrip.Padding = new Padding(8, 4, 0, 4);
            toolMenuStrip.RenderMode = ToolStripRenderMode.Professional;
            toolMenuStrip.Size = new Size(1200, 32);
            toolMenuStrip.TabIndex = 1;
            // 
            // toolSaveMenuItem
            // 
            toolSaveMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolSaveMenuItem.Font = new Font("Segoe UI", 11F);
            toolSaveMenuItem.Name = "toolSaveMenuItem";
            toolSaveMenuItem.Size = new Size(41, 24);
            toolSaveMenuItem.Text = "💾";
            toolSaveMenuItem.ToolTipText = "Save (Ctrl+S)";
            // 
            // toolNewMenuItem
            // 
            toolNewMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolNewMenuItem.Font = new Font("Segoe UI", 11F);
            toolNewMenuItem.Name = "toolNewMenuItem";
            toolNewMenuItem.Size = new Size(38, 24);
            toolNewMenuItem.Text = "📄";
            toolNewMenuItem.ToolTipText = "New Note (Ctrl+N)";
            // 
            // toolOpenMenuItem
            // 
            toolOpenMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolOpenMenuItem.Font = new Font("Segoe UI", 11F);
            toolOpenMenuItem.Name = "toolOpenMenuItem";
            toolOpenMenuItem.Size = new Size(42, 24);
            toolOpenMenuItem.Text = "📂";
            toolOpenMenuItem.ToolTipText = "Open Note (Ctrl+O)";
            // 
            // toolExportPdfMenuItem
            // 
            toolExportPdfMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolExportPdfMenuItem.Font = new Font("Segoe UI", 9F);
            toolExportPdfMenuItem.Name = "toolExportPdfMenuItem";
            toolExportPdfMenuItem.Size = new Size(50, 24);
            toolExportPdfMenuItem.Text = "⬇ PDF";
            toolExportPdfMenuItem.ToolTipText = "Export as PDF";
            // 
            // toolListViewMenuItem
            // 
            toolListViewMenuItem.BackColor = Color.FromArgb(70, 130, 180);
            toolListViewMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolListViewMenuItem.Font = new Font("Segoe UI", 11F);
            toolListViewMenuItem.Name = "toolListViewMenuItem";
            toolListViewMenuItem.Size = new Size(38, 24);
            toolListViewMenuItem.Text = "📋";
            toolListViewMenuItem.ToolTipText = "List View";
            // 
            // toolGridViewMenuItem
            // 
            toolGridViewMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolGridViewMenuItem.Font = new Font("Segoe UI", 11F);
            toolGridViewMenuItem.Name = "toolGridViewMenuItem";
            toolGridViewMenuItem.Size = new Size(42, 24);
            toolGridViewMenuItem.Text = "\U0001f9f1";
            toolGridViewMenuItem.ToolTipText = "Grid View";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 24);
            // 
            // toolSortByMenuItem
            // 
            toolSortByMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolSortByMenuItem.Name = "toolSortByMenuItem";
            toolSortByMenuItem.Size = new Size(69, 24);
            toolSortByMenuItem.Text = "Sort By ▼";
            toolSortByMenuItem.ToolTipText = "Sort Notes By";
            // 
            // toolSortOrderMenuItem
            // 
            toolSortOrderMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolSortOrderMenuItem.Font = new Font("Segoe UI", 10F);
            toolSortOrderMenuItem.Name = "toolSortOrderMenuItem";
            toolSortOrderMenuItem.Size = new Size(65, 24);
            toolSortOrderMenuItem.Text = "🔼 Asc";
            toolSortOrderMenuItem.ToolTipText = "Toggle Sort Order";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 24);
            // 
            // toolTitleOnlyMenuItem
            // 
            toolTitleOnlyMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolTitleOnlyMenuItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            toolTitleOnlyMenuItem.Name = "toolTitleOnlyMenuItem";
            toolTitleOnlyMenuItem.Size = new Size(41, 24);
            toolTitleOnlyMenuItem.Text = "🅰";
            toolTitleOnlyMenuItem.ToolTipText = "Title Only View";
            // 
            // toolOverviewMenuItem
            // 
            toolOverviewMenuItem.BackColor = Color.FromArgb(70, 130, 180);
            toolOverviewMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolOverviewMenuItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            toolOverviewMenuItem.Name = "toolOverviewMenuItem";
            toolOverviewMenuItem.Size = new Size(41, 24);
            toolOverviewMenuItem.Text = "🅱";
            toolOverviewMenuItem.ToolTipText = "Overview View";
            // 
            // toolComplexMenuItem
            // 
            toolComplexMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolComplexMenuItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            toolComplexMenuItem.Name = "toolComplexMenuItem";
            toolComplexMenuItem.Size = new Size(34, 24);
            toolComplexMenuItem.Text = "🅲";
            toolComplexMenuItem.ToolTipText = "Complex View";
            // 
            // toolFullMenuItem
            // 
            toolFullMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolFullMenuItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            toolFullMenuItem.Name = "toolFullMenuItem";
            toolFullMenuItem.Size = new Size(34, 24);
            toolFullMenuItem.Text = "🅳";
            toolFullMenuItem.ToolTipText = "Full View";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(6, 24);
            // 
            // lblSearchBy
            // 
            lblSearchBy.Name = "lblSearchBy";
            lblSearchBy.Size = new Size(61, 21);
            lblSearchBy.Text = "Search by:";
            // 
            // cbSearchBy
            // 
            cbSearchBy.BackColor = Color.FromArgb(60, 60, 64);
            cbSearchBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSearchBy.FlatStyle = FlatStyle.Flat;
            cbSearchBy.ForeColor = Color.White;
            cbSearchBy.Items.AddRange(new object[] { "Title", "Category", "Date Created", "Reminder Date" });
            cbSearchBy.Name = "cbSearchBy";
            cbSearchBy.Size = new Size(120, 24);
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(60, 60, 64);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.ForeColor = Color.White;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 24);
            txtSearch.ToolTipText = "Type to search...";
            // 
            // toolSearchButton
            // 
            toolSearchButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolSearchButton.Font = new Font("Segoe UI", 11F);
            toolSearchButton.Name = "toolSearchButton";
            toolSearchButton.Size = new Size(42, 24);
            toolSearchButton.Text = "🔍";
            toolSearchButton.ToolTipText = "Search";
            // 
            // mainContentPanel
            // 
            mainContentPanel.AutoScroll = true;
            mainContentPanel.BackColor = Color.FromArgb(245, 247, 250);
            mainContentPanel.Dock = DockStyle.Fill;
            mainContentPanel.Location = new Point(0, 56);
            mainContentPanel.Name = "mainContentPanel";
            mainContentPanel.Padding = new Padding(20);
            mainContentPanel.Size = new Size(1200, 544);
            mainContentPanel.TabIndex = 2;
            // 
            // sortInfoBar
            // 
            sortInfoBar.BackColor = Color.FromArgb(234, 234, 234);
            sortInfoBar.Controls.Add(lblNotesCount);
            sortInfoBar.Controls.Add(lblSortInfo);
            sortInfoBar.Dock = DockStyle.Bottom;
            sortInfoBar.Location = new Point(0, 600);
            sortInfoBar.Name = "sortInfoBar";
            sortInfoBar.Padding = new Padding(15, 5, 15, 5);
            sortInfoBar.Size = new Size(1200, 30);
            sortInfoBar.TabIndex = 3;
            // 
            // lblNotesCount
            // 
            lblNotesCount.AutoSize = true;
            lblNotesCount.Dock = DockStyle.Right;
            lblNotesCount.Font = new Font("Segoe UI", 9F);
            lblNotesCount.ForeColor = Color.FromArgb(60, 60, 60);
            lblNotesCount.Location = new Point(1074, 5);
            lblNotesCount.Name = "lblNotesCount";
            lblNotesCount.Padding = new Padding(0, 5, 0, 0);
            lblNotesCount.Size = new Size(111, 20);
            lblNotesCount.TabIndex = 1;
            lblNotesCount.Text = "Number of Notes: 0";
            // 
            // lblSortInfo
            // 
            lblSortInfo.AutoSize = true;
            lblSortInfo.Dock = DockStyle.Left;
            lblSortInfo.Font = new Font("Segoe UI", 9F);
            lblSortInfo.ForeColor = Color.FromArgb(60, 60, 60);
            lblSortInfo.Location = new Point(15, 5);
            lblSortInfo.Name = "lblSortInfo";
            lblSortInfo.Padding = new Padding(0, 5, 0, 0);
            lblSortInfo.Size = new Size(152, 20);
            lblSortInfo.TabIndex = 0;
            lblSortInfo.Text = "Sorted by: Title (Ascending)";
            // 
            // NotesList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1200, 630);
            Controls.Add(mainContentPanel);
            Controls.Add(sortInfoBar);
            Controls.Add(toolMenuStrip);
            Controls.Add(mainMenuStrip);
            MainMenuStrip = mainMenuStrip;
            Name = "NotesList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Notes Manager";
            mainMenuStrip.ResumeLayout(false);
            mainMenuStrip.PerformLayout();
            toolMenuStrip.ResumeLayout(false);
            toolMenuStrip.PerformLayout();
            sortInfoBar.ResumeLayout(false);
            sortInfoBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mainMenuStrip;
        private ToolStripMenuItem fileMenu;
        private ToolStripMenuItem fileNewNoteMenuItem;
        private ToolStripMenuItem fileSaveMenuItem;
        private ToolStripMenuItem fileOpenNoteMenuItem;
        private ToolStripMenuItem fileExportAsMenuItem;
        private ToolStripMenuItem exportAsPdfMenuItem;
        private ToolStripMenuItem exportAsWordMenuItem;
        private ToolStripMenuItem exportAsTextMenuItem;
        private ToolStripMenuItem exportAsJsonMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem listViewMenuItem;
        private ToolStripMenuItem gridViewMenuItem;
        private ToolStripMenuItem windowMenu;
        private ToolStripMenuItem viewMenuItem;
        private ToolStripMenuItem titleOnlyMenuItem;
        private ToolStripMenuItem overviewMenuItem;
        private ToolStripMenuItem complexMenuItem;
        private ToolStripMenuItem fullMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem sortByMenuItem;
        private ToolStripMenuItem sortByTitleMenuItem;
        private ToolStripMenuItem titleAscMenuItem;
        private ToolStripMenuItem titleDescMenuItem;
        private ToolStripMenuItem sortByCategoryMenuItem;
        private ToolStripMenuItem categoryAscMenuItem;
        private ToolStripMenuItem categoryDescMenuItem;
        private ToolStripMenuItem sortByDateMenuItem;
        private ToolStripMenuItem dateAscMenuItem;
        private ToolStripMenuItem dateDescMenuItem;
        private ToolStripMenuItem sortBySizeMenuItem;
        private ToolStripMenuItem sizeAscMenuItem;
        private ToolStripMenuItem sizeDescMenuItem;
        private ToolStripMenuItem helpMenu;
        private ToolStripMenuItem helpAboutMenuItem;
        private MenuStrip toolMenuStrip;
        private ToolStripMenuItem toolSaveMenuItem;
        private ToolStripMenuItem toolNewMenuItem;
        private ToolStripMenuItem toolOpenMenuItem;
        private ToolStripMenuItem toolExportPdfMenuItem;
        private ToolStripMenuItem toolListViewMenuItem;
        private ToolStripMenuItem toolGridViewMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem toolSortByMenuItem;
        private ToolStripMenuItem toolSortOrderMenuItem;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem toolTitleOnlyMenuItem;
        private ToolStripMenuItem toolOverviewMenuItem;
        private ToolStripMenuItem toolComplexMenuItem;
        private ToolStripMenuItem toolFullMenuItem;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripLabel lblSearchBy;
        private ToolStripComboBox cbSearchBy;
        private ToolStripTextBox txtSearch;
        private ToolStripMenuItem toolSearchButton;
        private FlowLayoutPanel mainContentPanel;
        private Panel sortInfoBar;
        private Label lblNotesCount;
        private Label lblSortInfo;
        private ToolTip toolTip;
    }
}