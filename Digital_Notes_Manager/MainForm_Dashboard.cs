using Digital_Notes_Manager.Models;
using Digital_Notes_Manager.MyControllers;
using Digital_Notes_Manager.Utilities;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using Font = System.Drawing.Font;
using Image = iTextSharp.text.Image;
using Rectangle = iTextSharp.text.Rectangle;
using User = Digital_Notes_Manager.Models.User;



namespace Digital_Notes_Manager
{
    public partial class MainForm_Dashboard : Form
    {
        // Private fields used for data context and user management.
        private DigitalNotesManagerSystemDBContext context;
        private User CurrentUser;
        private ToolStripMenuItem name;
        private ToolStripMenuItem emial;

        // Property for controlling ViewMode to prevent automatic return.
        private NotesDisplayControl.ViewMode _currentViewMode = NotesDisplayControl.ViewMode.Overview;

        // Public Property For All Sort Or Search By Controller For UseSortBy Class
        NotesDisplayControl noteControl;

        // Flag to prevent double-loading of notes.
        private bool _isLoadingNotes = false;

        // Flag to prevent double-refreshing.
        private bool _isRefreshing = false;

        // Last sort field for fallback.
        private string _lastSortField = "Date Created";

        // =============================================================
        // Constructor: MainForm_Dashboard(User user, string message)
        // Initializes the main dashboard with a user instance and displays a welcome notification.
        // =============================================================
        public MainForm_Dashboard(User user, string message) : this()
        {
            try
            {
                DisplayWelcomeNotification(message, user.Name);
                CurrentUser = user;
                InitializeDashboardComponents();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error initializing dashboard: {ex.Message}");
            }
        }

        // =============================================================
        // Default Constructor: MainForm_Dashboard()
        // Initializes the form, database context, event handlers, and loads a placeholder note display.
        // =============================================================
        // =============================================================
        // Default Constructor: MainForm_Dashboard()
        // =============================================================
        public MainForm_Dashboard()
        {
            InitializeComponent();
            InitializeEventHandlers();
            UseSortBy.mainContentPanel = mainContentPanel;
            context = new DigitalNotesManagerSystemDBContext();
            InitializeNotesDisplayControl();
            btnSidebarToggle.Tag = true.ToString();

            // ✅ تعديل ColumnStyle ليكون AutoSize بدلاً من Absolute
            //tableLayoutPanel1.ColumnStyles[0].SizeType = SizeType.Absolute;


            this.Load += async (s, e) =>
            {
                try
                {
                    LoadNotesAsync();
                    UpdateSidebarButtonColors(btnNotes);
                    userProfilePanel_Paint(userProfilePanel, null);
                }
                catch (Exception ex)
                {
                    ShowErrorMessage($"Error on Fetch Data in Form lOad Fun: {ex.Message}");
                }
            };
            this.DoubleBuffered = true;
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, sidebarPanel, new object[] { true });

        }

        // =============================================================
        // Displays a welcome notification for the user.
        // =============================================================
        private void DisplayWelcomeNotification(string message, string userName)
        {
            Notifications.Notify(message + userName, this, NotificationType.Success);
        }

        // =============================================================
        // Initializes the dashboard's logic and UI sections.
        // =============================================================
        private void InitializeDashboardComponents()
        {
            InitializeMenuLogic();
            InitializeSidebarLogic();
            InitializeUserProfileLogic();
            panelTopBar.Height = 35;
            ResizeClass.ResizeForm(this, panelTopBar);
        }

        // =============================================================
        // Shows an error message in a dialog box.
        // =============================================================
        private void ShowErrorMessage(string message)
        {
            // ✅ تفعيل الـ Form الأول
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => ShowErrorMessage(message)));
                return;
            }

            this.Activate();
            this.Focus();
            this.BringToFront();

            // ✅ إظهار MessageBox مع الـ Form كـ Owner
            MessageBox.Show(this, message, "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.DefaultDesktopOnly); // ✅ مهم!
        }

        // =============================================================
        // Initializes the notes display control and adds it to the main panel.
        // =============================================================
        private void InitializeNotesDisplayControl()
        {
            if (noteControl == null)
            {
                noteControl = new NotesDisplayControl();
                noteControl.Margin = new Padding(0, 0, 0, 30);
                mainContentPanel.Controls.Clear();
                mainContentPanel.Controls.Add(noteControl);
                //noteControl.Dock = DockStyle.Fill;

                noteControl.OnEditNote += OnEditNote;
                noteControl.OnDeleteNote += OnDeleteNote;
            }
        }

        // =============================================================
        // Handles edit note event from NotesDisplayControl.
        // =============================================================
        private void OnEditNote(object sender, int noteId)
        {
            try
            {
                var note = context.Notes.Find(noteId);
                if (note == null || note.UserId != CurrentUser.Id)
                {
                    ShowErrorMessage("Note not found or access denied.");
                    return;
                }
                OpenNote(note);
                Notifications.Notify("Note opened for editing.", this, NotificationType.Info);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error editing note: {ex.Message}");
            }
        }

        // =============================================================
        // Handles delete note event from NotesDisplayControl.
        // =============================================================
        private void OnDeleteNote(object sender, int noteId)
        {
            try
            {
                var note = context.Notes.Find(noteId);
                if (note == null || note.UserId != CurrentUser.Id)
                {
                    ShowErrorMessage("Note not found or access denied.");
                    return;
                }
                if (ConfirmDeletion("Are you sure you want to delete this note?"))
                {
                    context.Notes.Remove(note);
                    context.SaveChanges();
                    RefreshNotes();
                    Notifications.Notify("Note deleted successfully!", this, NotificationType.Info);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error deleting note: {ex.Message}");
            }
        }


        // =============================================================
        // Loads all notes related to the logged-in user and displays them.
        // =============================================================
        private async Task LoadNotesAsync(SortByThatItems? sortType = null)
        {
            if (_isLoadingNotes) return;
            _isLoadingNotes = true;
            mainContentPanel.SuspendLayout();

            try
            {
                // تحديد نوع الترتيب بناءً على الـ checked item في toolSortBy
                string sortField = DetermineSortByField();

                // تحديد ما إذا كان الترتيب تصاعدي أو تنازلي من toolAscenOrDescen.Tag
                bool isAsc = toolAscenOrDescen.Tag is bool tagValue ? tagValue : true; // افتراضي true لـ asc إذا مش محدد

                PrepareMainContentForNotes();

                var notes = await GetSortedNotesAsync(sortField, isAsc, sortType);
                var noteItems = ConvertNotesToDisplayItems(notes);

                DisplayNotes(noteItems);
                UpdateNotesCountLabel(); // تحديث العدد
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading notes: {ex.Message}");
            }
            finally
            {
                mainContentPanel.ResumeLayout(true);
                _isLoadingNotes = false;
            }
        }

        private async Task<List<Note>> GetSortedNotesAsync(string sortField, bool isAsc, SortByThatItems? sortType = null)
        {
            // إذا كان لديك SortBy مخصص يعمل على الـ DB → استخدمه (مع تعديل لـ asc/desc إذا أمكن)
            var sortedFromUtility = await Task.Run(() => UseSortBy.SortBy(context, sortType));

            if (sortedFromUtility?.Any() == true)
            {
                var userNotes = sortedFromUtility.Where(n => n.UserId == CurrentUser.Id).ToList();
                // تطبيق asc/desc إذا لزم الأمر (لكن إذا كان الـ utility لا يدعم، نستخدم الـ fallback)
                return userNotes;
            }

            // Fallback query مع تطبيق الـ sortField و isAsc
            var query = context.Notes
                               .Include(n => n.Category)
                               .Where(n => n.UserId == CurrentUser.Id);

            query = sortField switch
            {
                "Title" => isAsc ? query.OrderBy(n => n.Title) : query.OrderByDescending(n => n.Title),
                "Category" => isAsc ? query.OrderBy(n => n.Category.Name) : query.OrderByDescending(n => n.Category.Name),
                "Date Created" => isAsc ? query.OrderBy(n => n.CreatedDate) : query.OrderByDescending(n => n.CreatedDate),
                "Content Size" => isAsc ? query.OrderBy(n => n.ContentRtf.Length) : query.OrderByDescending(n => n.ContentRtf.Length),
                _ => query.OrderByDescending(n => n.CreatedDate) // Default fallback
            };

            return await query.ToListAsync();
        }
        // =============================================================
        // Prepares the main content panel for displaying notes.
        // =============================================================
        private void PrepareMainContentForNotes()
        {
            mainContentPanel.Controls.Clear();

            // 1. إضافة NotesDisplayControl
            if (noteControl == null)
            {
                noteControl = new NotesDisplayControl();
                noteControl.OnEditNote += OnEditNote;
                noteControl.OnDeleteNote += OnDeleteNote;
            }
            mainContentPanel.Controls.Add(noteControl);
            noteControl.Dock = DockStyle.Fill;

            // 2. إضافة sortInfoBar في الأسفل
            if (sortInfoBar != null)
            {
                mainContentPanel.Controls.Add(sortInfoBar);
                sortInfoBar.Dock = DockStyle.Bottom;      // تحت الـ control
                sortInfoBar.BringToFront();               // يظهر فوق الـ notes
                sortInfoBar.Height = 28;                  // ارتفاع مناسب
            }

            // 3. إعادة حساب الهوامش عند تغيير حجم الـ panel
            mainContentPanel.Resize -= MainContentPanel_Resize;
            mainContentPanel.Resize += MainContentPanel_Resize;
        }

        private void MainContentPanel_Resize(object sender, EventArgs e)
        {
            const double marginXPct = 0.10, marginYPct = 0.05;
            int mx = (int)(mainContentPanel.Width * marginXPct);
            int my = (int)(mainContentPanel.Height * marginYPct);

            noteControl.Location = new Point(mx, my);
            noteControl.Size = new Size(
                mainContentPanel.Width - 2 * mx,
                mainContentPanel.Height - 2 * my - (sortInfoBar?.Height ?? 0));
        }
        // =============================================================
        // Retrieves sorted notes from the database or fallback query.
        // =============================================================
        private async Task<List<Note>> GetSortedNotesAsync(SortByThatItems? sortType)
        {
            // إذا كان لديك SortBy مخصص يعمل على الـ DB → استخدمه
            var sortedFromUtility = await Task.Run(() => UseSortBy.SortBy(context, sortType));

            if (sortedFromUtility?.Any() == true)
                return sortedFromUtility.Where(n => n.UserId == CurrentUser.Id).ToList();

            // Fallback query
            return await context.Notes
                                .Include(n => n.Category)
                                .Where(n => n.UserId == CurrentUser.Id)
                                .OrderByDescending(n => n.CreatedDate)
                                .ToListAsync();   // <-- EF Core async
        }

        // =============================================================
        // Converts notes to display items for the UI.
        // =============================================================
        private List<NotesDisplayControl.NoteItem> ConvertNotesToDisplayItems(List<Note> notes)
        {
            return notes.Select(n => new NotesDisplayControl.NoteItem
            {
                Id = n.Id,
                Title = n.Title,
                Category = n.Category?.Name ?? "Uncategorized",
                Content = n.ContentRtf,
                CreatedDate = n.CreatedDate
            }).ToList();
        }

        // =============================================================
        // Sets and refreshes the display of notes in the control.
        // =============================================================
        private void DisplayNotes(List<NotesDisplayControl.NoteItem> noteItems)
        {
            // Check if noteItems is same as current to avoid unnecessary refresh.
            var currentItems = noteControl.GetNotes();
            if (currentItems != null && currentItems.SequenceEqual(noteItems))
                return;

            noteControl.SetNotes(noteItems);
            var viewMode = GetCurrentViewMode();
            var layout = GetCurrentLayout();
            noteControl.RefreshDisplay(viewMode, layout);
            noteControl.SetNotes(noteItems);
            //noteControl.RefreshDisplay(GetCurrentViewMode(), GetCurrentLayout());

            UpdateNotesCountLabel();          // <‑‑ هنا
            UpdateSortInfoBar();
        }

        // =============================================================
        // Gets the current view mode based on selected items.
        // =============================================================
        private NotesDisplayControl.ViewMode GetCurrentViewMode()
        {
            return _currentViewMode;
        }

        // =============================================================
        // Gets the current layout based on ViewType.
        // =============================================================
        private NotesDisplayControl.DisplayLayout GetCurrentLayout()
        {
            int viewTypeInt = (int)Utilities.UseSortBy.ViewType;
            return viewTypeInt == 0 ? NotesDisplayControl.DisplayLayout.List : NotesDisplayControl.DisplayLayout.Grid;
        }

        // =============================================================
        // Unified method to refresh notes.
        // =============================================================
        public void RefreshNotes()
        {
            if (!_isRefreshing && !_isLoadingNotes)
            {
                _isRefreshing = true;
                try
                {
                    LoadNotesAsync();
                }
                finally
                {
                    _isRefreshing = false;
                }
            }
        }

        // =============================================================
        // Initializes event handlers for menus and toolbars.
        // =============================================================
        private void InitializeEventHandlers()
        {
            userProfilePanel.Click += HandleUserProfilePanelClick;
            AttachSortOrderToggleHandlers();
            AttachViewModeHandlers();
            AttachViewTypeHandlers();
            AttachSortOrderHandlers();
        }

        // =============================================================
        // Handles click on user profile panel to show menu.
        // =============================================================
        private void HandleUserProfilePanelClick(object s, EventArgs e)
        {
            var menuLocation = userProfilePanel.PointToScreen(new Point(0, userProfilePanel.Height));
            userProfileMenu.Show(menuLocation);
        }

        // =============================================================
        // Attaches handlers for sort order toggle.
        // =============================================================
        private void AttachSortOrderToggleHandlers()
        {
            foreach (var item in new[] { toolSortOrderMenuItem, toolAscenOrDescen })
                item.Click += SortOrderToggle_Click;
        }

        // =============================================================
        // Attaches handlers for view mode selection.
        // =============================================================
        private void AttachViewModeHandlers()
        {
            AddClickHandlers(ViewMode_Click,
        titleOnlyMenuItem, overviewMenuItem, complexMenuItem, fullMenuItem,
        toolTitleOnlyMenuItem, toolOverviewMenuItem, toolComplexMenuItem, toolFullMenuItem);

            // ربط زر toolBtnViewsMode بشكل منفصل
            if (toolBtnViewsMode != null)
            {
                toolBtnViewsMode.Click -= toolBtnViewsMode_Click; // إزالة أي ربط سابق
                toolBtnViewsMode.Click += toolBtnViewsMode_Click; // إضافة الربط الجديد
            }
        }

        // =============================================================
        // Attaches handlers for view type selection (list or grid).
        // =============================================================
        private void AttachViewTypeHandlers()
        {
            AddClickHandlers(ViewType_Click,
                listViewMenuItem, gridViewMenuItem,
                toolStripMenuItem14, toolStripMenuItem15,
                toolListViewMenuItem, toolGridViewMenuItem,
                toolStripMenuItem20, toolStripMenuItem21);
        }

        // =============================================================
        // Attaches handlers for specific sort order selections.
        // =============================================================
        private void AttachSortOrderHandlers()
        {
            AddClickHandlers(SortOrder_Click,
                titleAscMenuItem, titleDescMenuItem, categoryAscMenuItem, categoryDescMenuItem,
                dateAscMenuItem, dateDescMenuItem, sizeAscMenuItem, sizeDescMenuItem,
                toolAscenOrDescen);
        }

        // =============================================================
        // Handles tool sort menu click.
        // =============================================================
        private void toolSortByToolMenu_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem != null)
            {
                MessageBox.Show($"You clicked: {clickedItem.Text}");
            }
        }

        // =============================================================
        // Handles toggling sort order (ascending/descending).
        // =============================================================
        private void SortOrderToggle_Click(object sender, EventArgs e)
        {
            var item = sender as ToolStripMenuItem;
            if (item == null) return;
            bool isAsc = bool.Parse(item.Tag.ToString());
            UpdateSortOrderItems(isAsc);
            UpdateSortInfoBar();
        }

        // =============================================================
        // Updates sort order menu items with new text and tag.
        // =============================================================
        private void UpdateSortOrderItems(bool isAsc)
        {
            string sortField = DetermineSortByField();
            if (string.IsNullOrEmpty(sortField) || sortField == "Unknown")
            {
                ReverseCurrentOrder();
                return;
            }
            UncheckAllSortOrderItems();
            ToolStripMenuItem ascItem = null;
            ToolStripMenuItem descItem = null;
            switch (sortField)
            {
                case "Title":
                    ascItem = titleAscMenuItem;
                    descItem = titleDescMenuItem;
                    break;
                case "Category":
                    ascItem = categoryAscMenuItem;
                    descItem = categoryDescMenuItem;
                    break;
                case "Date Created":
                    ascItem = dateAscMenuItem;
                    descItem = dateDescMenuItem;
                    break;
                case "Content Size":
                    ascItem = sizeAscMenuItem;
                    descItem = sizeDescMenuItem;
                    break;
            }
            if (isAsc)
            {
                ascItem.Checked = true;
                toolSortOrderMenuItem.Tag = "Ascending";
                toolAscenOrDescen.Text = "🔼 Asc";
                toolAscenOrDescen.Tag = true;
            }
            else
            {
                descItem.Checked = true;
                toolSortOrderMenuItem.Tag = "Descending";
                toolAscenOrDescen.Text = "🔽 Desc";
                toolAscenOrDescen.Tag = false;
            }
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl == null) return;
            var currentNotes = noteControl.GetNotes();
            if (currentNotes == null || !currentNotes.Any()) return;
            var sortedNotes = SortNoteItems(currentNotes, sortField, isAsc);
            noteControl.SetNotes(sortedNotes);
            var currentViewMode = GetCurrentViewMode();
            var currentLayout = GetCurrentLayout();
            noteControl.RefreshDisplay(currentViewMode, currentLayout);
            UpdateSortInfoBar();
        }

        // =============================================================
        // Unchecks all sort order menu items.
        // =============================================================
        private void UncheckAllSortOrderItems()
        {
            var allOrderItems = new[]
            {
                titleAscMenuItem, titleDescMenuItem,
                categoryAscMenuItem, categoryDescMenuItem,
                dateAscMenuItem, dateDescMenuItem,
                sizeAscMenuItem, sizeDescMenuItem
            };
            foreach (var item in allOrderItems)
            {
                if (item != null) item.Checked = false;
            }
        }

        // =============================================================
        // Reverses the current order if no specific field is checked.
        // =============================================================
        private void ReverseCurrentOrder()
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl == null) return;
            var currentNoteItems = noteControl.GetNotes();
            if (currentNoteItems == null || !currentNoteItems.Any()) return;
            var reversedItems = currentNoteItems.AsEnumerable().Reverse().ToList();
            noteControl.SetNotes(reversedItems);
            var currentViewMode = GetCurrentViewMode();
            var currentLayout = GetCurrentLayout();
            noteControl.RefreshDisplay(currentViewMode, currentLayout);
            bool currentIsAsc = toolSortOrderMenuItem.Tag?.ToString() == "Ascending";
            toolSortOrderMenuItem.Tag = currentIsAsc ? "Descending" : "Ascending";
            toolAscenOrDescen.Tag = !currentIsAsc;
            toolAscenOrDescen.Text = currentIsAsc ? "🔽 Desc" : "🔼 Asc";
        }

        // =============================================================
        // Sorts note items based on field and ascending flag.
        // =============================================================
        private List<NotesDisplayControl.NoteItem> SortNoteItems(List<NotesDisplayControl.NoteItem> noteItems, string field, bool ascending)
        {
            return field switch
            {
                "Title" => ascending ? noteItems.OrderBy(n => n.Title).ToList() : noteItems.OrderByDescending(n => n.Title).ToList(),
                "Category" => ascending ? noteItems.OrderBy(n => n.Category).ToList() : noteItems.OrderByDescending(n => n.Category).ToList(),
                "Date Created" => ascending ? noteItems.OrderBy(n => n.CreatedDate).ToList() : noteItems.OrderByDescending(n => n.CreatedDate).ToList(),
                "Content Size" => ascending ? noteItems.OrderBy(n => n.Content?.Length ?? 0).ToList() : noteItems.OrderByDescending(n => n.Content?.Length ?? 0).ToList(),
                _ => noteItems
            };
        }

        // =============================================================
        // Handles view mode change (e.g., Title Only).
        // =============================================================
        private void ViewMode_Click(object sender, EventArgs e)
        {
            var clicked = sender as ToolStripMenuItem;
            if (clicked == null) return;

            _currentViewMode = clicked.Text.ToLower() switch
            {
                var t when t.Contains("title") => NotesDisplayControl.ViewMode.TitleOnly,
                var t when t.Contains("overview") => NotesDisplayControl.ViewMode.Overview,
                var t when t.Contains("complex") => NotesDisplayControl.ViewMode.Complex,
                var t when t.Contains("full") => NotesDisplayControl.ViewMode.Full,
                _ => NotesDisplayControl.ViewMode.Overview
            };

            SynchronizeViewModeChecks(clicked);
            UpdateCurrentDisplay();
        }

        // =============================================================
        // Synchronizes the checked state for view mode menu items.
        // =============================================================
        private void SynchronizeViewModeChecks(ToolStripMenuItem clicked)
        {
            var allModes = new[]
            {
                titleOnlyMenuItem, overviewMenuItem, complexMenuItem, fullMenuItem,
                titleOnlyMenuItem, overviewMenuItem, complexMenuItem, fullMenuItem
            };
            foreach (var i in allModes) i.Checked = false;
            foreach (var i in allModes.Where(i => i.Text == clicked.Text))
                i.Checked = true;
        }

        // =============================================================
        // Handles view type change (List/Grid).
        // =============================================================
        private void ViewType_Click(object sender, EventArgs e)
        {
            var clicked = sender as ToolStripMenuItem;
            if (clicked == null) return;
            SynchronizeViewTypeChecks(clicked);
            UpdateCurrentDisplay();
        }

        // =============================================================
        // Synchronizes the checked state for view type menu items.
        // =============================================================
        private void SynchronizeViewTypeChecks(ToolStripMenuItem clicked)
        {
            var allViews = new[]
            {
                listViewMenuItem, gridViewMenuItem,
                toolStripMenuItem14, toolStripMenuItem15
            };
            foreach (var i in allViews) i.Checked = false;
            foreach (var i in allViews.Where(i => i.Text == clicked.Text))
                i.Checked = true;
        }

        // =============================================================
        // Handles sort order click (Asc/Desc).
        // =============================================================
        private void SortOrder_Click(object sender, EventArgs e)
        {
            var clicked = sender as ToolStripMenuItem;
            if (clicked?.OwnerItem is ToolStripMenuItem parent)
            {
                UncheckSiblingItems(parent);
                clicked.Checked = true;
                UpdateSortInfoBar();
            }
        }

        // =============================================================
        // Unchecks all sibling menu items in a dropdown.
        // =============================================================
        private void UncheckSiblingItems(ToolStripMenuItem parent)
        {
            foreach (ToolStripMenuItem i in parent.DropDownItems)
                i.Checked = false;
        }

        // =============================================================
        // Handles parent sort by click (auto Asc).
        // =============================================================
        private void SortByParent_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item && item.DropDownItems.Count > 0)
                SortOrder_Click(item.DropDownItems[0], EventArgs.Empty);
        }

        // =============================================================
        // Handles toolbar sort menu click.
        // =============================================================
        private void SortByToolMenu_Click(object sender, EventArgs e)
        {
            var name = (sender as ToolStripMenuItem)?.Name ?? "";
            ApplyToolbarSort(name);
        }

        // =============================================================
        // Applies sorting based on toolbar button name.
        // =============================================================
        private void ApplyToolbarSort(string name)
        {
            if (name.Contains("Title")) SortOrder_Click(titleAscMenuItem, EventArgs.Empty);
            else if (name.Contains("Category")) SortOrder_Click(categoryAscMenuItem, EventArgs.Empty);
            else if (name.Contains("Date")) SortOrder_Click(dateAscMenuItem, EventArgs.Empty);
            else if (name.Contains("Size") || name.Contains("Content")) SortOrder_Click(sizeAscMenuItem, EventArgs.Empty);
        }

        // =============================================================
        // Updates the status label to reflect current sort field and order.
        // =============================================================
        private void UpdateSortInfoBar()
        {
            string sortBy = DetermineSortByField();
            string sortOrder = toolSortOrderMenuItem.Tag?.ToString() ?? "Ascending";
            lblSortInfo.Text = $"Sorted by: {sortBy} ({sortOrder})";
        }

        // =============================================================
        // Determines the current sort by field based on checked menu items, including toolbar.
        // =============================================================
        private string DetermineSortByField()
        {
            if (titleAscMenuItem.Checked || titleDescMenuItem.Checked || toolSortByName.Checked)
                return "Title";
            if (categoryAscMenuItem.Checked || categoryDescMenuItem.Checked || toolSortByCategory.Checked)
                return "Category";
            if (dateAscMenuItem.Checked || dateDescMenuItem.Checked || toolSortByDate.Checked)
                return "Date Created";
            if (sizeAscMenuItem.Checked || sizeDescMenuItem.Checked || toolSortByContent.Checked)
                return "Content Size";
            return _lastSortField;  // Fallback to last field
        }

        // =============================================================
        // Sidebar toggle animation variables.
        // =============================================================
        //private bool isSidebarExpanded = true;
        private bool isAnimating = false;
        //private const int SidebarCollapsedWidth = 80;
        //private const int SidebarExpandedWidth = 200;
        //private int SidebarStep = 50; // خطوة أصغر = حركة أنعم

        //private void ToggleSidebar(object sender, EventArgs e)
        //{
        //    if (isAnimating) return;

        //    isAnimating = true;
        //    isSidebarExpanded = !isSidebarExpanded;

        //    int targetWidth = isSidebarExpanded ? SidebarExpandedWidth : SidebarCollapsedWidth;
        //    tableLayoutPanel1.ColumnStyles[0].SizeType = SizeType.Absolute;

        //    // تشغيل الأنيميشن في Thread منفصل
        //    Task.Run(async () =>
        //    {
        //        while (true)
        //        {
        //            float currentWidth = 0;

        //            // لازم نقرأ و نحدث الـ UI من نفس الـ UI Thread
        //            this.Invoke(new Action(() =>
        //            {
        //                currentWidth = tableLayoutPanel1.ColumnStyles[0].Width;
        //            }));

        //            if (Math.Abs(currentWidth - targetWidth) < SidebarStep)
        //                break; // وصلنا للهدف

        //            float newWidth = currentWidth + (currentWidth < targetWidth ? SidebarStep : -SidebarStep);

        //            // ضبط الحدود
        //            newWidth = Math.Clamp(newWidth, SidebarCollapsedWidth, SidebarExpandedWidth);

        //            // تحديث العرض على واجهة المستخدم
        //            this.Invoke(new Action(() =>
        //            {
        //                tableLayoutPanel1.SuspendLayout();

        //                tableLayoutPanel1.ColumnStyles[0].Width = newWidth;
        //                sidebarPanel.Width = (int)newWidth;

        //                tableLayoutPanel1.ResumeLayout(false);
        //                tableLayoutPanel1.PerformLayout();
        //            }));


        //            await Task.Delay(10); // التأخير بين كل خطوة
        //        }

        //        // تأكد من إنهاء الأنيميشن في النهاية على القيمة الصحيحة
        //        this.Invoke(new Action(() =>
        //        {
        //            tableLayoutPanel1.ColumnStyles[0].Width = targetWidth;
        //            sidebarPanel.Width = targetWidth;
        //        }));

        //        isAnimating = false;
        //    });
        //}

        private bool isSidebarExpanded = true;
        private const int SidebarCollapsedWidth = 80;
        private const int SidebarExpandedWidth = 200;


        private async void ToggleSidebar(object sender, EventArgs e)
        {
            if (isAnimating) return; // علشان متشتغلش مرتين ورا بعض
            isAnimating = true;

            //// 🧩 1️⃣ نوقف الرسم مؤقتًا
            //this.SuspendLayout();

            // 🧩 2️⃣ نغير النصوص بالأيقونات أو العكس
            foreach (Control ctrl in sidebarPanel.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.Text = isSidebarExpanded
                        ? GetButtonIcon(btn.Name)
                        : GetOriginalButtonText(btn.Name);
                }
            }

            // 🧩 3️⃣ نغير عرض البانل
            sidebarPanel.Width = isSidebarExpanded ? 80 : 200;

            // 🧩 4️⃣ نغير عرض العمود الأول
            tableLayoutPanel1.ColumnStyles[0].SizeType = SizeType.Absolute;
            tableLayoutPanel1.ColumnStyles[0].Width = isSidebarExpanded ? 100 : 200;

            // 🕒 5️⃣ نستنى ثانيتين قبل نسمح بإعادة الرسم
            await Task.Delay(100);

            // 🧩 6️⃣ نرجّع التحديث والرسم
            //this.ResumeLayout(true);
            //this.Refresh();

            // 🧩 7️⃣ نقلب الحالة
            isSidebarExpanded = !isSidebarExpanded;
            isAnimating = false;
        }

        int expandedWidth = 200;
        int collapsedWidth = 80;
        int step = 10;
        private void TimerToggleSidebar_Tick(object s, EventArgs e)
        {
            Notifications.Notfy("Begain Hte ITmer ", this);
            try
            {
                Debug.WriteLine("Tick Entered ....");

                // تحديد إذا كان حالياً في وضع مصغّر أو لا من الـ Tag
                bool isCollapsed = bool.Parse(btnSidebarToggle.Tag?.ToString() ?? "false");

                // تعديل العرض تدريجياً
                if (isCollapsed)
                {
                    tableLayoutPanel1.ColumnStyles[0].Width += step;
                    tableLayoutPanel1.ColumnStyles[0].Width += step;

                    // لما يوصل للحجم الكبير يوقف
                    if (tableLayoutPanel1.ColumnStyles[0].Width >= expandedWidth)
                    {
                        tableLayoutPanel1.ColumnStyles[0].Width = expandedWidth;
                        tableLayoutPanel1.ColumnStyles[0].Width = expandedWidth;
                        btnSidebarToggle.Tag = "false";
                        TimerToggleSidebar.Stop();
                    }
                }
                else
                {
                    tableLayoutPanel1.ColumnStyles[0].Width -= step;
                    tableLayoutPanel1.ColumnStyles[0].Width -= step;

                    // لما يوصل للحجم الصغير يوقف
                    if (tableLayoutPanel1.ColumnStyles[0].Width <= collapsedWidth)
                    {
                        tableLayoutPanel1.ColumnStyles[0].Width = collapsedWidth;
                        tableLayoutPanel1.ColumnStyles[0].Width = collapsedWidth;
                        btnSidebarToggle.Tag = "true";
                        TimerToggleSidebar.Stop();
                    }
                }

                Debug.WriteLine("Tick outing ....");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("TICK ERROR: " + ex.Message);
            }
        }
        // ============================================
        // النصوص الكاملة
        // ============================================
        private string GetOriginalButtonText(string btnName)
        {
            return btnName switch
            {
                "btnNotes" => "📝    MyNotes",
                "btnCategories" => "📁    Categories",
                "btnTasks" => "📅    Tasks",
                "btnSearch" => "🔍    Search",
                "btnSettings" => "⚙️    Settings",
                "btnLogout" => "🚪    Logout",
                _ => ""
            };
        }

        // ============================================
        // الأيقونات فقط
        // ============================================
        private string GetButtonIcon(string btnName)
        {
            return btnName switch
            {
                "btnNotes" => "📝",
                "btnCategories" => "📁",
                "btnTasks" => "📅",
                "btnSearch" => "🔍",
                "btnSettings" => "⚙️",
                "btnLogout" => "🚪",
                _ => ""
            };
        }

        // ============================================
        // شنو اللي يحصل:
        // ============================================
        // 1. اضغط الزر
        // 2. على طول: Sidebar يتكبر أو يتصغر فوري
        // 3. على طول: أيقونات الأزرار تتغير
        // 4. على طول: أيقونة الزر الرئيسي تتغير
        // بدون حركة، الكل بلحظة! ⚡
        // ============================================

        // ============================================
        // أو الحل البسيط جداً بدون Async:
        // ============================================
        /*
        private void ToggleSidebar(object sender, EventArgs e)
        {
            if (isAnimating) return;

            isAnimating = true;
            isSidebarExpanded = !isSidebarExpanded;

            int targetWidth = isSidebarExpanded ? SidebarExpandedWidth : SidebarCollapsedWidth;

            Task.Run(async () =>
            {
                while (tableLayoutPanel1.ColumnStyles[0].Width != targetWidth)
                {
                    int newWidth = tableLayoutPanel1.ColumnStyles[0].Width;

                    if (tableLayoutPanel1.ColumnStyles[0].Width < targetWidth)
                        newWidth += SidebarStep;
                    else
                        newWidth -= SidebarStep;

                    newWidth = Math.Min(newWidth, targetWidth);
                    newWidth = Math.Max(newWidth, SidebarCollapsedWidth);

                    int finalWidth = newWidth;
                    tableLayoutPanel1.ColumnStyles[0].Invoke(new Action(() =>
                    {
                        tableLayoutPanel1.ColumnStyles[0].Width = finalWidth;
                        tableLayoutPanel1.ColumnStyles[0].Width = finalWidth;
                    }));

                    await Task.Delay(10);
                }

                isAnimating = false;
            });
        }
        */
        // ============================================
        // ملاحظات:
        // ============================================
        // Application.DoEvents() = ✅ تحديث الـ UI أثناء الحركة
        // Thread.Sleep(5) = ✅ تأخير 5ms فقط (smooth جداً)
        // SidebarStep = 10 = ✅ خطوات صغيرة (أسلس من 20)
        // ============================================
        // 4️⃣ تأكد من الخصائص في InitializeComponent (Designer):
        // في Designer.cs بتاعك تأكد أن:
        // - TimerToggleSidebar.Interval = 20 ✅
        // - سيارة btnSidebarToggle.Tag = "True" (أو false) ✅
        // - سيارة btnSidebarToggle.Click += ToggleSidebar ✅

        // 5️⃣ يمكن حذف هذا الكود القديم من ToggleSidebar:
        // btnSidebarToggle.Tag = !bool.Parse(btnSidebarToggle.Tag.ToString());
        // هذا السطر كان يسبب مشاكل! نحن لا نحتاجه

        //private void TimerToggleSidebar_Tick(object s, EventArgs e)
        //{
        //    Notifications.Notfy("Tick Entered ....  ", this);
        //    if (bool.Parse(btnSidebarToggle.Tag.ToString()))
        //    {
        //        tableLayoutPanel1.ColumnStyles[0].Width -= SidebarStep;
        //        tableLayoutPanel1.ColumnStyles[0].Width -= SidebarStep;
        //    }
        //    else
        //    {
        //        tableLayoutPanel1.ColumnStyles[0].Width += SidebarStep;
        //        tableLayoutPanel1.ColumnStyles[0].Width += SidebarStep;
        //    }
        //    if (tableLayoutPanel1.ColumnStyles[0].Width >= SidebarExpandedWidth || tableLayoutPanel1.ColumnStyles[0].Width <= SidebarCollapsedWidth)
        //        TimerToggleSidebar.Stop();
        //    Notifications.Notfy("Tick outing ....  ", this);
        //}
        //private void TimerToggleSidebar_Tick(object s, EventArgs e)
        //{
        //    try
        //    {
        //        Debug.WriteLine("Tick Entered ....");

        //        bool isCollapsed = bool.Parse(btnSidebarToggle.Tag?.ToString() ?? "false");

        //        if (isCollapsed)
        //        {
        //            tableLayoutPanel1.ColumnStyles[0].Width -= SidebarStep;
        //            tableLayoutPanel1.ColumnStyles[0].Width -= SidebarStep;
        //        }
        //        else
        //        {
        //            tableLayoutPanel1.ColumnStyles[0].Width += SidebarStep;
        //            tableLayoutPanel1.ColumnStyles[0].Width += SidebarStep;
        //        }

        //        if (tableLayoutPanel1.ColumnStyles[0].Width >= SidebarExpandedWidth ||
        //            tableLayoutPanel1.ColumnStyles[0].Width <= SidebarCollapsedWidth)
        //        {
        //            TimerToggleSidebar.Stop();
        //        }

        //        Debug.WriteLine("Tick outing ....");
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine("TICK ERROR: " + ex.Message);
        //    }
        //}



        // ==========================================================================
        // النصوص الأصلية
        // ==========================================================================
        //private string GetOriginalButtonText(string btnName)
        //{
        //    return btnName switch
        //    {
        //        "btnNotes" => "📝    MyNotes",
        //        "btnCategories" => "📁    Categories",
        //        "btnTasks" => "📅    Tasks",
        //        "btnSearch" => "🔍 Search",
        //        "btnSettings" => "⚙️    Settings",
        //        "btnLogout" => "🚪    Logout",
        //        _ => ""
        //    };
        //}

        //// ==========================================================================
        //// الأيقونات فقط
        //// ==========================================================================
        //private string GetButtonIcon(string btnName)
        //{
        //    return btnName switch
        //    {
        //        "btnNotes" => "📝",
        //        "btnCategories" => "📁",
        //        "btnTasks" => "📅",
        //        "btnSearch" => "🔍",
        //        "btnSettings" => "⚙️",
        //        "btnLogout" => "🚪",
        //        _ => ""
        //    };
        //}

        // =============================================================
        // Window control buttons (Minimize, Maximize, Close).
        // =============================================================
        private void btnMinimize_Click(object s, EventArgs e)
            => WindowState = FormWindowState.Minimized;

        private void btnMaximize_Click(object s, EventArgs e)
        {
            bool isMax = WindowState == FormWindowState.Maximized;
            WindowState = isMax ? FormWindowState.Normal : FormWindowState.Maximized;
            btnMaximize.Text = isMax ? "☐" : "❐";
        }

        private void btnClose_Click(object s, EventArgs e)
            => Application.Exit();

        // =============================================================
        // Efficiently attaches the same click handler to multiple ToolStripMenuItem controls.
        // =============================================================
        private void AddClickHandlers(EventHandler handler, params ToolStripMenuItem[] items)
        {
            foreach (var item in items.Where(i => i != null))
                item.Click += handler;
        }

        // =============================================================
        // Changes text color for menu items on drop down opening/closing.
        // =============================================================
        private void MenuItem_DropDownOpening(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item)
                item.ForeColor = Color.Black;
        }

        private void MenuItem_DropDownClosed(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item)
                item.ForeColor = Color.White;
        }

        // =============================================================
        // Displays user menu below the profile picture when clicked.
        // =============================================================
        private void UserProfilePicture_Click(object sender, EventArgs e)
        {
            var screenPoint = userProfilePicture.PointToScreen(
                new Point(userProfilePicture.Width - userProfileMenu.Width, userProfilePicture.Height)
            );
            userProfileMenu.Show(screenPoint);
        }

        // =============================================================
        // Customizes profile picture to circular shape and initializes profile menu items.
        // =============================================================
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            MakeProfilePictureCircular();
            InitializeUserProfileMenuItems();

            // إعادة رسم الصورة عند تحميل النموذج
            userProfilePanel.Invalidate();
        }

        // =============================================================
        // Makes the user profile picture circular.
        // =============================================================
        private void MakeProfilePictureCircular()
        {
            if (userProfilePicture.Width > 0 && userProfilePicture.Height > 0)
            {
                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddEllipse(0, 0, userProfilePicture.Width - 1, userProfilePicture.Height - 1);
                userProfilePicture.Region = new Region(gp);
            }
        }

        // =============================================================
        // Initializes the user profile dropdown menu items.
        // =============================================================
        private void InitializeUserProfileMenuItems()
        {
            NameOfProfile.Text = CurrentUser.Name;
            EmailForProfile.Text = CurrentUser.Email;
            myAccountMenuItem.Text = "My Account";
            changePhotoMenuItem.Text = "Change Photo";
            RemovePhotoMenuItem.Text = "Remove Photo";
            signOutMenuItem.Text = "Sign Out";
            userProfileMenu.Items.AddRange(new ToolStripItem[]
            {
                myAccountMenuItem,
                changePhotoMenuItem,
                RemovePhotoMenuItem,
                new ToolStripSeparator(),
                signOutMenuItem
            });
        }

        // =============================================================
        // Sidebar button: Notes - Loads notes and updates button colors.
        // =============================================================

        private async void btnNotes_Click(object sender, EventArgs e)
        {
            await LoadNotesAsync();               // <-- async/await
            UpdateSidebarButtonColors(btnNotes);
            UpdateNotesCountLabel();              // سنضيفه لاحقًا
        }

        // =============================================================
        // Updates sidebar button colors to highlight the selected one.
        // =============================================================
        private void UpdateSidebarButtonColors(Button selectedButton)
        {
            Color selectedColor = Color.FromArgb(70, 130, 180);
            Color defaultColor = Color.FromArgb(55, 55, 60);

            if (btnNotes != null) btnNotes.BackColor = (btnNotes == selectedButton) ? selectedColor : defaultColor;
            if (btnCategories != null) btnCategories.BackColor = (btnCategories == selectedButton) ? selectedColor : defaultColor;
            if (btnSearch != null) btnSearch.BackColor = (btnSearch == selectedButton) ? selectedColor : defaultColor;
            if (btnSettings != null) btnSettings.BackColor = (btnSettings == selectedButton) ? selectedColor : defaultColor;
        }


        //private void UpdateNotesCountLabel()
        //{
        //    int count = noteControl?.GetNotes()?.Count ?? 0;
        //    lblNotesCount.Text = $"Number of Notes: {count}";

        //    // إعادة وضع الـ Label داخل sortInfoBar لتجنب الخروج عن الحدود
        //    if (sortInfoBar != null)
        //    {
        //        lblNotesCount.Location = new Point(
        //            sortInfoBar.Width - lblNotesCount.Width - 12,
        //            (sortInfoBar.Height - lblNotesCount.Height) / 2);
        //    }
        //}

        private void UpdateNotesCountLabel()
        {
            // 1️⃣ ابحث عن أول NotesDisplayControl موجود في mainContentPanel
            var activeNoteControl = mainContentPanel.Controls
                .OfType<NotesDisplayControl>()
                .FirstOrDefault();

            // 2️⃣ احسب عدد الملاحظات المعروضة حاليًا فقط
            int visibleNotesCount = activeNoteControl?.GetNotes()?.Count ?? 0;

            // 3️⃣ حدّث النص
            lblNotesCount.Text = $"Number of Notes: {visibleNotesCount}";

            // 4️⃣ إعادة وضع الـ Label داخل sortInfoBar (محاذاة لليمين)
            if (sortInfoBar != null && lblNotesCount.Parent == sortInfoBar)
            {
                lblNotesCount.Location = new Point(
                    sortInfoBar.Width - lblNotesCount.Width - 12,
                    (sortInfoBar.Height - lblNotesCount.Height) / 2);
            }
        }


        // =============================================================
        // Loads and displays categories.
        // =============================================================
        private void LoadCategories()
        {
            mainContentPanel.Controls.Clear();
            try
            {
                Panel categoriesPanel = CreateCategoriesBasePanel();
                Button btnAddCategory = CreateAddCategoryButton();
                FlowLayoutPanel flowLayout = CreateCategoriesFlowPanel();
                AddCategoriesCards(flowLayout);
                mainContentPanel.Controls.Add(categoriesPanel);
                categoriesPanel.Controls.Add(flowLayout);
                categoriesPanel.Controls.Add(btnAddCategory);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading categories: {ex.Message}");
            }
        }

        // =============================================================
        // Creates the base panel for categories with header.
        // =============================================================
        private Panel CreateCategoriesBasePanel()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 249, 250),
                Padding = new Padding(15)
            };
            Label headerLabel = new Label
            {
                Text = "Categories",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 130, 180),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(headerLabel);
            return panel;
        }

        // =============================================================
        // Creates the "Add New Category" button.
        // =============================================================
        private Button CreateAddCategoryButton()
        {
            Button btnAddCategory = new Button
            {
                Text = "➕ Add New Category",
                Size = new Size(200, 40),
                Dock = DockStyle.Top,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 10, 0, 10)
            };
            btnAddCategory.Click += BtnAddCategory_Click;
            return btnAddCategory;
        }

        // =============================================================
        // Creates the flow panel for category cards.
        // =============================================================
        private FlowLayoutPanel CreateCategoriesFlowPanel()
        {
            FlowLayoutPanel flowLayout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 10, 0, 0)
            };
            return flowLayout;
        }

        // =============================================================
        // Adds category cards to the flow panel.
        // =============================================================
        private void AddCategoriesCards(FlowLayoutPanel flowLayout)
        {
            var categories = GetCategoriesWithNoteCounts();
            foreach (var categoryData in categories)
            {
                Panel categoryCard = CreateCategoryCard(categoryData.Category, categoryData.NoteCount);
                flowLayout.Controls.Add(categoryCard);
            }
        }

        // =============================================================
        // Retrieves categories with their note counts.
        // =============================================================
        private List<dynamic> GetCategoriesWithNoteCounts()
        {
            return context.Categories
                .Include(c => c.Notes).Where(cat => cat.UserId == CurrentUser.Id)
                .Select(c => new
                {
                    Category = c,
                    NoteCount = c.Notes.Count(n => n.UserId == CurrentUser.Id)
                })
                .OrderByDescending(x => x.NoteCount)
                .ToList<dynamic>();
        }

        // =============================================================
        // Sidebar button: Categories - Loads categories and updates button colors.
        // =============================================================
        private void btnCategories_Click(object sender, EventArgs e)
        {
            LoadCategories();
            UpdateSidebarButtonColors(btnCategories);
            UpdateNotesCountLabel();              // سنضيفه لاحقًا
        }

        // =============================================================
        // Constructs a custom panel to display category information.
        // =============================================================
        private Panel CreateCategoryCard(Category category, int noteCount)
        {
            Panel card = InitializeCategoryCardPanel();
            AddHoverEffectsToCard(card);
            AddLabelsToCategoryCard(card, category.Name, noteCount);
            AddButtonsToCategoryCard(card, category);
            card.Click += (s, e) => ShowCategoryNotes(category);
            return card;
        }

        // =============================================================
        // Initializes the basic category card panel.
        // =============================================================
        private Panel InitializeCategoryCardPanel()
        {
            Panel card = new Panel();
            card.Size = new Size(200, 120);
            card.BackColor = Color.White;
            card.Margin = new Padding(10, 50, 10, 0);
            card.Padding = new Padding(10);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Cursor = Cursors.Hand;
            return card;
        }

        // =============================================================
        // Adds hover effects to the category card.
        // =============================================================
        private void AddHoverEffectsToCard(Panel card)
        {
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(245, 245, 245);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;
        }

        // =============================================================
        // Adds name and count labels to the category card.
        // =============================================================
        private void AddLabelsToCategoryCard(Panel card, string name, int noteCount)
        {
            Label lblName = new Label { Text = name, Font = new Font("Segoe UI", 12f, FontStyle.Bold), Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleCenter };
            Label lblCount = new Label { Text = $"Notes Count: {noteCount}", Font = new Font("Segoe UI", 10f), ForeColor = Color.FromArgb(70, 130, 180), Dock = DockStyle.Top, Height = 25, TextAlign = ContentAlignment.MiddleCenter };
            card.Controls.Add(lblCount);
            card.Controls.Add(lblName);
        }

        // =============================================================
        // Adds edit and delete buttons to the category card.
        // =============================================================
        private void AddButtonsToCategoryCard(Panel card, Category category)
        {
            Panel buttonsPanel = new Panel { Dock = DockStyle.Bottom, Height = 35 };
            Button btnEdit = new Button { Text = "✎ Edit", FlatStyle = FlatStyle.Flat, Size = new Size(70, 30), Location = new Point(10, 2), BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White };
            btnEdit.Click += (s, e) => EditCategory(category);
            Button btnDelete = new Button { Text = "🗑 Delete", FlatStyle = FlatStyle.Flat, Size = new Size(70, 30), Location = new Point(90, 2), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White };
            btnDelete.Click += (s, e) => DeleteCategory(category);
            buttonsPanel.Controls.Add(btnEdit);
            buttonsPanel.Controls.Add(btnDelete);
            card.Controls.Add(buttonsPanel);
        }

        // =============================================================
        // Opens modal dialog to add new category.
        // =============================================================
        private void BtnAddCategory_Click(object sender, EventArgs e)
        {
            using (var inputBox = CreateInputDialog("Add New Category"))
            {
                if (inputBox.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(inputBox.Controls.OfType<TextBox>().First().Text))
                {
                    string categoryName = inputBox.Controls.OfType<TextBox>().First().Text;
                    AddNewCategory(new Category { Name = categoryName,UserId = CurrentUser.Id});
                    btnCategories_Click(this, EventArgs.Empty);
                }
            }

           
        }

        public void BtnAddCategory_ClickProperty(object sender, EventArgs e)
        {
            BtnAddCategory_Click(sender, e);

        }
        // =============================================================
        // Creates an input dialog form for category name.
        // =============================================================
        private Form CreateInputDialog(string title)
        {
            var inputBox = new Form { Text = title, Size = new Size(300, 150), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            TextBox txtName = new TextBox { Size = new Size(200, 25), Location = new Point(50, 20) };
            Button btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(50, 60) };
            Button btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(150, 60) };
            inputBox.Controls.Add(txtName);
            inputBox.Controls.Add(btnOk);
            inputBox.Controls.Add(btnCancel);
            inputBox.AcceptButton = btnOk;
            inputBox.CancelButton = btnCancel;
            return inputBox;
        }

        // =============================================================
        // Adds a new category to the database.
        // =============================================================
        private void AddNewCategory(Category category)
        {
            //var category = new Category { };
            context.Categories.Add(category);
            context.SaveChanges();
        }

        // =============================================================
        // Opens modal dialog to edit category name.
        // =============================================================
        private void EditCategory(Category category)
        {
            using (var inputBox = CreateInputDialog("Edit Category"))
            {
                var txtName = inputBox.Controls.OfType<TextBox>().First();
                txtName.Text = category.Name;
                if (inputBox.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txtName.Text))
                {
                    category.Name = txtName.Text;
                    context.SaveChanges();
                    btnCategories_Click(this, EventArgs.Empty);
                }
            }
        }

        // =============================================================
        // Prompts confirmation and deletes category if no notes.
        // =============================================================
        private void DeleteCategory(Category category)
        {
            if (ConfirmDeletion("Are you sure you want to delete this category?"))
            {
                if (HasNotes(category))
                {
                    Notifications.Notify("Can't Remove this Category, Coz it's Content about Some note", this, NotificationType.Info);
                }
                else
                {
                    context.Categories.Remove(category);
                    context.SaveChanges();
                    btnCategories_Click(this, EventArgs.Empty);
                }
            }
        }

        // =============================================================
        // Shows confirmation dialog for deletion.
        // =============================================================
        private bool ConfirmDeletion(string message)
        {
            this.Activate();
            return MessageBox.Show(message, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // =============================================================
        // Checks if category contains any notes.
        // =============================================================
        private bool HasNotes(Category category)
        {
            return context.Notes.Any(n => n.CategoryId == category.Id);
        }

        // =============================================================
        // Sidebar button: Search - Initializes search interface.
        // =============================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                InitializeSearchInterface();
                UpdateSidebarButtonColors(btnSearch);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error in search: {ex.Message}");
            }
        }

        // =============================================================
        // Initializes the search panel and controls.
        // =============================================================
        private void InitializeSearchInterface()
        {
            mainContentPanel.Controls.Clear();
            Panel searchPanel = CreateSearchPanel();
            TableLayoutPanel searchLayout = CreateSearchLayout();
            NotesDisplayControl noteControl = new NotesDisplayControl();
            mainContentPanel.Controls.Add(noteControl);
            noteControl.Dock = DockStyle.Fill;
            noteControl.OnEditNote += OnEditNote;
            noteControl.OnDeleteNote += OnDeleteNote;
            AddSearchControlsToLayout(searchLayout, noteControl);
            searchPanel.Controls.Add(searchLayout);
            mainContentPanel.Controls.Add(searchPanel);
        }

        // =============================================================
        // Creates the search panel.
        // =============================================================
        private Panel CreateSearchPanel()
        {
            return new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(248, 249, 250), Padding = new Padding(15) };
        }

        // =============================================================
        // Creates the layout for search controls.
        // =============================================================
        private TableLayoutPanel CreateSearchLayout()
        {
            TableLayoutPanel searchLayout = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 3, RowCount = 1, Height = 40, Padding = new Padding(5) };
            return searchLayout;
        }

        // =============================================================
        // Adds search controls to the layout.
        // =============================================================
        private void AddSearchControlsToLayout(TableLayoutPanel searchLayout, NotesDisplayControl noteControl)
        {
            ComboBox cbSearchType = new ComboBox { Items = { "Title", "Content", "Category", "Date" }, SelectedIndex = 0, Width = 150 };
            TextBox txtSearchQuery = new TextBox { PlaceholderText = "Enter search term...", Width = 300 };
            Button btnDoSearch = new Button { Text = "Search", BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Width = 100 };
            btnDoSearch.Click += (s, ev) => PerformNoteSearch(txtSearchQuery.Text, cbSearchType.SelectedItem.ToString(), noteControl);
            searchLayout.Controls.Add(cbSearchType, 0, 0);
            searchLayout.Controls.Add(txtSearchQuery, 1, 0);
            searchLayout.Controls.Add(btnDoSearch, 2, 0);
        }

        // =============================================================
        // Performs note search and displays results.
        // =============================================================
        private void PerformNoteSearch(string query, string searchType, NotesDisplayControl noteControl)
        {
            try
            {
                if (string.IsNullOrEmpty(query))
                {
                    noteControl.SetNotes(new List<NotesDisplayControl.NoteItem>());
                    noteControl.RefreshDisplay(GetCurrentViewMode(), GetCurrentLayout());
                    return;
                }
                var notes = GetFilteredNotes(query, searchType).ToList();
                var noteItems = ConvertNotesToDisplayItems(notes);
                noteControl.SetNotes(noteItems);
                noteControl.RefreshDisplay(GetCurrentViewMode(), GetCurrentLayout());
                if (!notes.Any())
                {
                    Notifications.Notify("No results found", this, NotificationType.Warning);
                }
                else
                {
                    Notifications.Notify($"Found {notes.Count} results", this, NotificationType.Success);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error performing search: {ex.Message}");
            }
        }

        // =============================================================
        // Gets filtered notes based on search type and query.
        // =============================================================
        private IQueryable<Note> GetFilteredNotes(string query, string searchType)
        {
            var notes = context.Notes.Include(n => n.Category).Where(n => n.UserId == CurrentUser.Id);
            switch (searchType)
            {
                case "Title":
                    notes = notes.Where(n => n.Title.Contains(query));
                    break;
                case "Content":
                    notes = notes.Where(n => n.ContentRtf.Contains(query));
                    break;
                case "Category":
                    notes = notes.Where(n => n.Category.Name.Contains(query));
                    break;
                case "Date":
                    if (DateTime.TryParse(query, out DateTime searchDate))
                        notes = notes.Where(n => n.CreatedDate.Date == searchDate.Date);
                    break;
            }
            return notes;
        }

        // =============================================================
        // Launches NoteEditorForm for an existing note.
        // =============================================================
        private void OpenNote(Note note)
        {
            try
            {
                string originalRtf = note.ContentRtf;
                string originalTitle = note.Title;
                int? originalCategoryId = note.CategoryId;
                NoteEditorForm editor = new NoteEditorForm(note);
                ConfigureNoteEditor(editor);
                editor.FormClosing += (sender, e) => HandleNoteEditorClosing(sender, e, note, originalRtf, originalTitle, originalCategoryId);
                editor.Show();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error opening note: {ex.Message}");
            }
        }

        // =============================================================
        // Configures the note editor form properties.
        // =============================================================
        private void ConfigureNoteEditor(NoteEditorForm editor)
        {
            //editor.StartPosition = FormStartPosition.CenterScreen;
            //editor.FormBorderStyle = FormBorderStyle.Sizable;
            //editor.WindowState = FormWindowState.Normal;
        }

        // =============================================================
        // Handles closing of note editor, restoring original if canceled.
        // =============================================================
        private void HandleNoteEditorClosing(object sender, FormClosingEventArgs e, Note note, string originalRtf, string originalTitle, int? originalCategoryId)
        {
            if (e.CloseReason == CloseReason.UserClosing &&
                (e.CloseReason == CloseReason.UserClosing || (sender as Form)?.DialogResult == null))
            {
                RestoreNoteOriginalState(note.Id, originalRtf, originalTitle, originalCategoryId, note.ModifiedDate ?? DateTime.Now);
            }
            RefreshNotes();
        }

        // =============================================================
        // Restores the note to its original state in the database.
        // =============================================================
        private void RestoreNoteOriginalState(int noteId, string originalRtf, string originalTitle, int? originalCategoryId, DateTime modifiedDate)
        {
            using (var context = new DigitalNotesManagerSystemDBContext())
            {
                var noteToRestore = context.Notes.Find(noteId);
                if (noteToRestore != null)
                {
                    noteToRestore.ContentRtf = originalRtf;
                    noteToRestore.Title = originalTitle;
                    noteToRestore.CategoryId = originalCategoryId;
                    noteToRestore.ModifiedDate = modifiedDate;
                    context.SaveChanges();
                }
            }
        }

        // =============================================================
        // Sidebar button: Settings - Initializes settings interface.
        // =============================================================
        private void btnSettings_Click(object sender, EventArgs e)
        {
            try
            {
                InitializeSettingsInterface();
                UpdateSidebarButtonColors(btnSettings);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading settings: {ex.Message}");
            }
        }

        // =============================================================
        // Initializes the settings panel and controls.
        // =============================================================
        private void InitializeSettingsInterface()
        {
            mainContentPanel.Controls.Clear();
            Panel settingsPanel = CreateSettingsPanel();
            TableLayoutPanel settingsLayout = CreateSettingsLayout();
            AddSettingsOptions(settingsLayout);
            Button btnSaveSettings = CreateSaveSettingsButton(settingsLayout);
            settingsPanel.Controls.Add(btnSaveSettings);
            settingsPanel.Controls.Add(settingsLayout);
            mainContentPanel.Controls.Add(settingsPanel);
        }

        // =============================================================
        // Creates the settings panel.
        // =============================================================
        private Panel CreateSettingsPanel()
        {
            return new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 249, 250), Padding = new Padding(20) };
        }

        // =============================================================
        // Creates the layout for settings.
        // =============================================================
        private TableLayoutPanel CreateSettingsLayout()
        {
            TableLayoutPanel settingsLayout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(10) };
            settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            return settingsLayout;
        }

        // =============================================================
        // Updates all setting options to the layout.
        // =============================================================
        private void AddSettingsOptions(TableLayoutPanel settingsLayout)
        {
            AddSettingRow(settingsLayout, "Default View:", CreateViewComboBox());
            AddSettingRow(settingsLayout, "Auto-Save:", CreateCheckBox("Enable auto-save every 5 minutes"));
            AddSettingRow(settingsLayout, "Theme:", CreateThemeComboBox());
            AddSettingRow(settingsLayout, "Font Size:", CreateFontSizeComboBox());
            AddSettingRow(settingsLayout, "Language:", CreateLanguageComboBox());
        }

        // =============================================================
        // Creates the save settings button.
        // =============================================================
        private Button CreateSaveSettingsButton(TableLayoutPanel settingsLayout)
        {
            Button btnSaveSettings = new Button { Text = "Save Settings", BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(120, 35) };
            btnSaveSettings.Location = new Point(20, settingsLayout.Bottom + 20);
            btnSaveSettings.Click += (s, e) => SaveSettings();
            return btnSaveSettings;
        }

        // =============================================================
        // Adds a label and control as a new row in settings layout.
        // =============================================================
        private void AddSettingRow(TableLayoutPanel layout, string labelText, Control control)
        {
            Label lbl = new Label { Text = labelText, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 10, 0) };
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(lbl, 0, layout.RowCount - 1);
            layout.Controls.Add(control, 1, layout.RowCount - 1);
        }

        // =============================================================
        // Creates combo box for default view mode.
        // =============================================================
        private ComboBox CreateViewComboBox()
        {
            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "Title Only", "Overview", "Complex", "Full" });
            cb.SelectedIndex = 1;
            cb.SelectedIndexChanged += (s, e) =>
            {
                var viewMode = GetCurrentViewMode();
                var layout = GetCurrentLayout();
                noteControl.RefreshDisplay(viewMode, layout);
            };
            return cb;
        }

        // =============================================================
        // Creates check box for settings.
        // =============================================================
        private CheckBox CreateCheckBox(string text)
        {
            return new CheckBox { Text = text };
        }

        // =============================================================
        // Creates combo box for theme selection.
        // =============================================================
        private ComboBox CreateThemeComboBox()
        {
            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "Light", "Dark", "System" });
            cb.SelectedIndex = 0;
            return cb;
        }

        // =============================================================
        // Creates combo box for font size selection.
        // =============================================================
        private ComboBox CreateFontSizeComboBox()
        {
            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "Small", "Medium", "Large" });
            cb.SelectedIndex = 1;
            return cb;
        }

        // =============================================================
        // Creates combo box for language selection.
        // =============================================================
        private ComboBox CreateLanguageComboBox()
        {
            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "English", "Arabic" });
            cb.SelectedIndex = 0;
            return cb;
        }

        // =============================================================
        // Sidebar button: Logout - Confirms and restarts application.
        // =============================================================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (ConfirmLogout())
            {
                this.Close();
                Application.Restart();
            }
        }

        // =============================================================
        // Confirms logout with the user.
        // =============================================================
        private bool ConfirmLogout()
        {
            this.Activate();
            return MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // =============================================================
        // Clears main content and displays notes for selected category.
        // =============================================================
        private void ShowCategoryNotes(Category category)
        {
            try
            {
                mainContentPanel.Controls.Clear();
                NotesDisplayControl noteControl = new NotesDisplayControl();
                mainContentPanel.Controls.Add(noteControl);
                mainContentPanel.Controls.Add(sortInfoBar);
                sortInfoBar.Dock = DockStyle.Bottom;
                noteControl.Dock = DockStyle.Fill;
                //noteControl.Margin = new Padding(100,50,100,30);
                noteControl.OnEditNote += OnEditNote;
                noteControl.OnDeleteNote += OnDeleteNote;
                var notes = GetNotesForCategory(category);
                var noteItems = ConvertNotesToDisplayItems(notes);
                AddCategoryHeader(category.Name);
                AddBackToCategoriesButton();
                DisplayCategoryNotes(noteControl, noteItems);
                AddEmptyCategoryLabelIfNeeded(noteItems);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading category notes: {ex.Message}");
            }
        }

        // =============================================================
        // Gets notes for a specific category.
        // =============================================================
        private List<Note> GetNotesForCategory(Category category)
        {
            return context.Notes
                .Where(n => n.CategoryId == category.Id && n.UserId == CurrentUser.Id)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        // =============================================================
        // Adds header label for category.
        // =============================================================
        private void AddCategoryHeader(string categoryName)
        {
            Label lblHeader = new Label { Text = $"Notes in category: {categoryName}", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(70, 130, 180), Dock = DockStyle.Top, Height = 40, TextAlign = ContentAlignment.MiddleCenter };
            mainContentPanel.Controls.Add(lblHeader);
        }

        // =============================================================
        // Adds back button to return to categories.
        // =============================================================
        private void AddBackToCategoriesButton()
        {
            Button btnBack = new Button { Text = "← Back to Categories", Font = new Font("Segoe UI", 9f), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, Size = new Size(150, 30), Location = new Point(10, 5) };
            btnBack.Click += (s, e) => btnCategories_Click(this, EventArgs.Empty);
            mainContentPanel.Controls.Add(btnBack);
        }

        // =============================================================
        // Displays notes in the category.
        // =============================================================
        private void DisplayCategoryNotes(NotesDisplayControl noteControl, List<NotesDisplayControl.NoteItem> noteItems)
        {
            noteControl.SetNotes(noteItems);
            noteControl.RefreshDisplay(GetCurrentViewMode(), GetCurrentLayout());
        }

        // =============================================================
        // Adds label if category has no notes.
        // =============================================================
        private void AddEmptyCategoryLabelIfNeeded(List<NotesDisplayControl.NoteItem> noteItems)
        {
            if (!noteItems.Any())
            {
                Label lblEmpty = new Label { Text = "No notes in this category", Font = new Font("Segoe UI", 10f), ForeColor = Color.Gray, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
                mainContentPanel.Controls.Add(lblEmpty);
            }
        }

        // =============================================================
        // Menu item click to open new note editor.
        // =============================================================
        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            NoteEditorForm note = new NoteEditorForm(CurrentUser.Id);
            note.FormClosing += (s, ev) =>
            {
                if (note.DialogResult == DialogResult.OK)
                {
                    RefreshNotes();
                    Notifications.Notify("New note added successfully!", this, NotificationType.Success);
                }
            };
            note.Show();
        }

        // =============================================================
        // Initializes sidebar button logic and bindings.
        // =============================================================
        private void InitializeSidebarLogic()
        {
            btnNotes.Click -= btnNotes_Click;
            btnNotes.Click += btnNotes_Click;

            btnCategories.Click += (s, e) =>
            {
                LoadCategories();
                UpdateSidebarButtonColors(btnCategories);
            };
            btnSearch.Click += (s, e) =>
            {
                InitializeSearchInterface();
                UpdateSidebarButtonColors(btnSearch);
            };
            btnSettings.Click += (s, e) =>
            {
                InitializeSettingsInterface();
                UpdateSidebarButtonColors(btnSettings);
            };
        }

        // =============================================================
        // Initializes menu bar logic and bindings.
        // =============================================================
        private void InitializeMenuLogic()
        {
            fileNewNoteMenuItem.Click += HandleFileNewNote;
            fileSaveMenuItem.Click += HandleFileSave;
            editToolStripMenuItem.DropDownOpening += HandleEditMenuOpening;
            titleOnlyMenuItem.Click += HandleViewTitleOnly;
            overviewMenuItem.Click += HandleViewOverview;
            fileExportAsMenuItem.Click += HandleFileExport;
        }

        // =============================================================
        // Handles creating a new note.
        // =============================================================
        private void HandleFileNewNote(object s, EventArgs e)
        {
            var editor = new NoteEditorForm(CurrentUser.Id);
            editor.FormClosing += (s, ev) =>
            {
                if (editor.DialogResult == DialogResult.OK)
                {
                    RefreshNotes();
                    Notifications.Notify("New note added successfully!", this, NotificationType.Success);
                }
            };
            editor.Show(this);
        }

        // =============================================================
        // Handles saving the current note.
        // =============================================================
        private void HandleFileSave(object s, EventArgs e)
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl?.GetSelectedNote() != null)
            {
                context.SaveChanges();
                Notifications.Notify("Note saved successfully!", this, NotificationType.Success);
            }
        }

        // =============================================================
        // Handles edit menu opening, enabling items based on selection.
        // =============================================================
        private void HandleEditMenuOpening(object s, EventArgs e)
        {
            var hasSelectedNote = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault()?.GetSelectedNote() != null;
            cutToolStripMenuItem.Enabled = hasSelectedNote;
            copyToolStripMenuItem.Enabled = hasSelectedNote;
            pasteToolStripMenuItem.Enabled = Clipboard.ContainsText();
        }

        // =============================================================
        // Handles Title Only view.
        // =============================================================
        private void HandleViewTitleOnly(object s, EventArgs e)
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl != null)
            {
                noteControl.RefreshDisplay(NotesDisplayControl.ViewMode.TitleOnly, GetCurrentLayout());
            }
        }

        // =============================================================
        // Handles Overview view.
        // =============================================================
        private void HandleViewOverview(object s, EventArgs e)
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl != null)
            {
                noteControl.RefreshDisplay(NotesDisplayControl.ViewMode.Overview, GetCurrentLayout());
            }
        }

        // =============================================================
        // Handles exporting the selected note.
        // =============================================================
        private void HandleFileExport(object s, EventArgs e)
        {
            var selectedNote = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault()?.GetSelectedNote();
            if (selectedNote != null)
            {
                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Rich Text Format|*.rtf|Text File|*.txt|All Files|*.*" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(sfd.FileName, selectedNote.Content);
                        Notifications.Notify("Note exported successfully!", this, NotificationType.Info);
                    }
                }
            }
        }

        // =============================================================
        // Initializes user profile menu and event handlers.
        // =============================================================
        private void InitializeUserProfileLogic()
        {
            userProfilePicture.Click += (s, e) => ShowUserProfileMenu();
            myAccountMenuItem.Click += HandleMyAccountClick;
            changePhotoMenuItem.Click += HandleChangePhotoClick;
            RemovePhotoMenuItem.Click += ChangePhotoMenuItem_Click;
            signOutMenuItem.Click += HandleSignOutClick;
        }

        private void ChangePhotoMenuItem_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp" })
            {
                var user = context.Users.Find(CurrentUser.Id);
                if (user != null)
                {
                    user.ImagePath = null;
                    //Properties.Resources.default_user; // تأكد من تحديث الكائن الحالي

                    // تحديث الصورة في الـ UI فورًا
                    CurrentUser.ImagePath = null;
                    context.SaveChanges();
                    // إعادة رسم الـ Panel فورًا
                    userProfilePanel.Invalidate(); // هذا يُطلق Paint Event
                    userProfilePanel.Update();

                    Notifications.Notify("Profile picture Removed successfully!", this, NotificationType.Info);
                }
            }
        }

        // =============================================================
        // Handles showing user's account information.
        // =============================================================
        private void HandleMyAccountClick(object s, EventArgs e)
        {
            var user = context.Users.Find(CurrentUser.Id);
            if (user != null)
            {
                MessageBox.Show($"Name: {user.Name}\nEmail: {user.Email}\nPhone: {user.Phone}", "Account Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // =============================================================
        // Handles changing profile photo.
        // =============================================================
        private async void HandleChangePhotoClick(object s, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var user = context.Users.Find(CurrentUser.Id);
                    if (user != null)
                    {
                        user.ImagePath = ofd.FileName;
                        await context.SaveChangesAsync();

                        // تحديث الصورة في الـ UI فورًا
                        CurrentUser.ImagePath = ofd.FileName; // تأكد من تحديث الكائن الحالي

                        // إعادة رسم الـ Panel فورًا
                        userProfilePanel.Invalidate(); // هذا يُطلق Paint Event
                        userProfilePanel.Update();

                        Notifications.Notify("Profile picture updated successfully!", this, NotificationType.Info);
                    }
                }
            }
        }

        // =============================================================
        // Handles sign out.
        // =============================================================
        private void HandleSignOutClick(object s, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                Application.Restart();
            }
        }

        // =============================================================
        // Displays user profile menu below profile picture, with dynamic user data.
        // =============================================================
        private void ShowUserProfileMenu()
        {
            try
            {
                // Dynamic creation or update for user info items
                if (userProfileMenu.Items.Count == 0 || !userProfileMenu.Items.ContainsKey("NameOfProfile"))
                {
                    NameOfProfile = new ToolStripMenuItem { Text = CurrentUser.Name };
                    EmailForProfile = new ToolStripMenuItem { Text = CurrentUser.Email };

                }
                else
                {
                    NameOfProfile.Text = CurrentUser.Name;
                    EmailForProfile.Text = CurrentUser.Email;
                }

                userProfileMenu.Items.Clear();
                userProfileMenu.Items.AddRange(new ToolStripItem[] { NameOfProfile, EmailForProfile });
                userProfileMenu.Items.Add(myAccountMenuItem);
                userProfileMenu.Items.Add(changePhotoMenuItem);
                userProfileMenu.Items.Add(new ToolStripSeparator());
                userProfileMenu.Items.Add(signOutMenuItem);

                var locationPoint = userProfilePicture.PointToScreen(new Point(0, userProfilePicture.Height));
                userProfileMenu.Show(locationPoint);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error showing profile menu: {ex.Message}");
            }
        }

        // =============================================================
        // Initializes search panel with input controls and results.
        // =============================================================
        private void InitializeSearchPanel()
        {
            try
            {
                mainContentPanel.Controls.Clear();
                Panel searchPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 249, 250), Padding = new Padding(15) };

                TableLayoutPanel searchLayout = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 3, RowCount = 1, Height = 40 };

                ComboBox cbSearchType = new ComboBox { Items = { "Title", "Content", "Category", "Date" }, SelectedIndex = 0, Width = 150 };
                TextBox txtSearch = new TextBox { PlaceholderText = "Enter search term...", Width = 300 };
                Button btnDoSearch = new Button { Text = "Search", BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, Width = 100 };

                FlowLayoutPanel resultsPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };

                btnDoSearch.Click += (s, e) => PerformSearch(txtSearch.Text, cbSearchType.Text, resultsPanel);

                searchLayout.Controls.Add(cbSearchType, 0, 0);
                searchLayout.Controls.Add(txtSearch, 1, 0);
                searchLayout.Controls.Add(btnDoSearch, 2, 0);

                searchPanel.Controls.Add(resultsPanel);
                searchPanel.Controls.Add(searchLayout);
                mainContentPanel.Controls.Add(searchPanel);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error initializing search panel: {ex.Message}");
            }
        }

        // =============================================================
        // Initializes settings panel with customization options.
        // =============================================================
        private void InitializeSettingsPanel()
        {
            try
            {
                mainContentPanel.Controls.Clear();
                Panel settingsPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 249, 250), Padding = new Padding(20) };

                TableLayoutPanel settingsLayout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
                settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
                settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));

                AddSettingRow(settingsLayout, "Default View:", CreateViewComboBox());
                AddSettingRow(settingsLayout, "Auto-Save:", CreateCheckBox("Enable auto-save every 5 minutes"));
                AddSettingRow(settingsLayout, "Theme:", CreateThemeComboBox());
                AddSettingRow(settingsLayout, "Font Size:", CreateFontSizeComboBox());
                AddSettingRow(settingsLayout, "Language:", CreateLanguageComboBox());

                Button btnSaveSettings = new Button { Text = "Save Settings", BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, Size = new Size(120, 35) };
                btnSaveSettings.Click += (s, e) => SaveSettings();

                settingsPanel.Controls.Add(btnSaveSettings);
                settingsPanel.Controls.Add(settingsLayout);
                mainContentPanel.Controls.Add(settingsPanel);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error initializing settings panel: {ex.Message}");
            }
        }

        // =============================================================
        // Performs search for notes and displays results in flow panel.
        // =============================================================
        private void PerformSearch(string searchText, string searchType, FlowLayoutPanel resultsPanel)
        {
            try
            {
                resultsPanel.Controls.Clear();
                if (string.IsNullOrEmpty(searchText)) return;

                var notes = GetFilteredNotes(searchText, searchType).ToList();
                foreach (var note in notes)
                {
                    var notePanel = CreateSearchResultPanel(note);
                    resultsPanel.Controls.Add(notePanel);
                }

                if (!notes.Any())
                {
                    Label lblNoResults = new Label { Text = "No results found", AutoSize = true, ForeColor = Color.Gray };
                    resultsPanel.Controls.Add(lblNoResults);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error performing search: {ex.Message}");
            }
        }

        // =============================================================
        // Saves user settings and shows success notification.
        // =============================================================
        private void SaveSettings()
        {
            try
            {
                Notifications.Notify("Settings saved successfully!", this, NotificationType.Info);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error saving settings: {ex.Message}");
            }
        }

        // =============================================================
        // Creates UI panel to display a single note in search results.
        // =============================================================
        private Panel CreateSearchResultPanel(Note note)
        {
            Panel panel = new Panel
            {
                Size = new Size(mainContentPanel.Width - 50, 80),
                BackColor = Color.White,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 0, 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label { Text = note.Title, Font = new Font("Segoe UI", 11f, FontStyle.Bold), Location = new Point(10, 10), AutoSize = true };
            Label lblCategory = new Label { Text = $"Category: {note.Category?.Name ?? "Uncategorized"}", Location = new Point(10, 35), ForeColor = Color.FromArgb(70, 130, 180), AutoSize = true };
            Label lblDate = new Label { Text = note.CreatedDate.ToString("dd/MM/yyyy HH:mm"), Location = new Point(10, 55), ForeColor = Color.Gray, AutoSize = true };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblCategory);
            panel.Controls.Add(lblDate);

            Button btnEdit = new Button
            {
                Text = "✎",
                Size = new Size(25, 20),
                Location = new Point(panel.Width - 60, 25),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnEdit.Click += (s, e) => OnEditNote(this, note.Id);
            panel.Controls.Add(btnEdit);

            Button btnDelete = new Button
            {
                Text = "🗑",
                Size = new Size(25, 20),
                Location = new Point(panel.Width - 30, 25),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnDelete.Click += (s, e) => OnDeleteNote(this, note.Id);
            panel.Controls.Add(btnDelete);

            panel.Click += (s, e) => OpenNote(note);

            return panel;
        }

        // =============================================================
        // Initializes toolbar with icons and click handlers.
        // =============================================================
        private void InitializeToolbar()
        {
            try
            {
                ConfigureSaveButton();
                ConfigureNewDocumentButton();
                ConfigureOpenButton();
                ConfigureExportButton();
                ConfigureCopyButton();
                ConfigureSortButton();
                ConfigureViewTypeButton();
                ConfigurePrintButton();
                ConfigureSearchControls();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error initializing toolbar: {ex.Message}");
            }
        }

        // =============================================================
        // Configures save button in toolbar.
        // =============================================================
        private void ConfigureSaveButton()
        {
            if (toolStripMenuItem16 != null && toolStripMenuItem16.Tag == null)
            {
                toolStripMenuItem16.Text = "💾";
                toolStripMenuItem16.ToolTipText = "Save current document";
                toolStripMenuItem16.Click += (s, e) =>
                {
                    var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                    if (noteControl?.GetSelectedNote() != null)
                    {
                        context.SaveChanges();
                        Notifications.Notify("Document saved successfully!", this, NotificationType.Info);
                    }
                };
                toolStripMenuItem16.Tag = true;
            }
        }

        // =============================================================
        // Configures new document button in toolbar.
        // =============================================================
        private void ConfigureNewDocumentButton()
        {
            if (toolStripMenuItem17 != null && toolStripMenuItem17.Tag == null)
            {
                toolStripMenuItem17.Text = "📄";
                toolStripMenuItem17.ToolTipText = "Create new document";
                toolStripMenuItem17.Click += (s, e) =>
                {
                    var editor = new NoteEditorForm(CurrentUser.Id);
                    editor.Show();
                };
                toolStripMenuItem17.Tag = true;
            }
        }

        // =============================================================
        // Configures open button in toolbar.
        // =============================================================
        private void ConfigureOpenButton()
        {
            if (toolStripMenuItem18 != null && toolStripMenuItem18.Tag == null)
            {
                toolStripMenuItem18.Text = "📂";
                toolStripMenuItem18.ToolTipText = "Open existing document";
                toolStripMenuItem18.Click += (s, e) => LoadNotesAsync();
                toolStripMenuItem18.Tag = true;
            }
        }

        // =============================================================
        // Configures export button in toolbar.
        // =============================================================
        private void ConfigureExportButton()
        {
            if (toolConvertToPDF != null && toolConvertToPDF.Tag == null)
            {
                toolConvertToPDF.Text = "⬇";
                toolConvertToPDF.ToolTipText = "Export document";
                toolConvertToPDF.Click += (s, e) => ExportCurrentNote();
                toolConvertToPDF.Tag = true;
            }
        }

        // =============================================================
        // Configures copy button in toolbar.
        // =============================================================
        private void ConfigureCopyButton()
        {
            if (toolStripMenuItem20 != null && toolStripMenuItem20.Tag == null)
            {
                toolStripMenuItem20.Text = "📋";
                toolStripMenuItem20.ToolTipText = "Copy selected content";
                toolStripMenuItem20.Click += (s, e) =>
                {
                    var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                    if (noteControl?.GetSelectedNote() != null)
                    {
                        Clipboard.SetText(noteControl.GetSelectedNote().Content);
                        Notifications.Notify("Content copied to clipboard", this, NotificationType.Info);
                    }
                };
                toolStripMenuItem20.Tag = true;
            }
        }

        // =============================================================
        // Configures sort button in toolbar.
        // =============================================================
        private void ConfigureSortButton()
        {
            if (toolSortBy != null && toolSortBy.Tag == null)
            {
                toolSortBy.Text = "🔄";
                toolSortBy.DropDownItems.Clear();

                var sortOptions = new[] {
                    ("Title", "A-Z", true),
                    ("Title", "Z-A", false),
                    ("Date", "Newest", false),
                    ("Date", "Oldest", true),
                    ("Category", "A-Z", true),
                    ("Category", "Z-A", false)
                };

                foreach (var (field, direction, ascending) in sortOptions)
                {
                    var item = new ToolStripMenuItem($"{field} ({direction})");
                    item.Click += (s, e) => SortNotes(field, ascending);
                    toolSortBy.DropDownItems.Add(item);
                }

                toolSortBy.Tag = true;
            }
        }

        // =============================================================
        // Configures view type button in toolbar.
        // =============================================================
        private void ConfigureViewTypeButton()
        {
            if (toolStripMenuItem24 != null && toolStripMenuItem24.Tag == null)
            {
                toolStripMenuItem24.Text = "👁";
                toolStripMenuItem24.DropDownItems.Clear();

                var viewModes = new[] {
                    ("Title Only", NotesDisplayControl.ViewMode.TitleOnly),
                    ("Overview", NotesDisplayControl.ViewMode.Overview),
                    ("Complex", NotesDisplayControl.ViewMode.Complex),
                    ("Full", NotesDisplayControl.ViewMode.Full)
                };

                foreach (var (text, mode) in viewModes)
                {
                    var item = new ToolStripMenuItem(text);
                    item.Click += (s, e) =>
                    {
                        var control = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                        control?.RefreshDisplay(mode);
                    };
                    toolStripMenuItem24.DropDownItems.Add(item);
                }

                toolStripMenuItem24.Tag = true;
            }
        }

        // =============================================================
        // Configures print button in toolbar.
        // =============================================================
        private void ConfigurePrintButton()
        {
            if (toolBtnViewsMode != null && toolBtnViewsMode.Tag == null)
            {
                toolBtnViewsMode.Text = "🖨";
                toolBtnViewsMode.ToolTipText = "Print document";
                toolBtnViewsMode.Click += (s, e) => PrintCurrentNote();
                toolBtnViewsMode.Tag = true;
            }
        }

        // =============================================================
        // Configures search controls in toolbar.
        // =============================================================
        private void ConfigureSearchControls()
        {
            if (toolStripComboBox1 != null && toolStripTextBox1 != null && toolSearchButton != null)
            {
                toolStripComboBox1.Items.Clear();
                toolStripComboBox1.Items.AddRange(new[] { "Title", "Content", "Category", "Date" });
                toolStripComboBox1.SelectedIndex = 0;

                toolStripTextBox1.Text = "";
                toolSearchButton.Text = "🔍";
                toolSearchButton.Click += (s, e) => PerformSearch(
                    toolStripTextBox1.Text,
                    toolStripComboBox1.SelectedItem?.ToString() ?? "Title",
                    mainContentPanel.Controls.OfType<FlowLayoutPanel>().FirstOrDefault()
                );

                toolStripTextBox1.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                        toolSearchButton.PerformClick();
                };
            }
        }

        // =============================================================
        // Exports the selected note to file.
        // =============================================================
        private void ExportCurrentNote()
        {
            try
            {
                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                var selectedNote = noteControl?.GetSelectedNote();
                if (selectedNote == null) return;

                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Rich Text Format|*.rtf|Text File|*.txt|PDF File|*.pdf|All Files|*.*" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        string ext = Path.GetExtension(sfd.FileName).ToLower();
                        ExportNoteToFile(selectedNote.Content, sfd.FileName, ext);
                        Notifications.Notify($"Note exported successfully as {ext}!", this, NotificationType.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error exporting note: {ex.Message}");
            }
        }

        // =============================================================
        // Exports note content to specified file format.
        // =============================================================
        private void ExportNoteToFile(string content, string fileName, string ext)
        {
            switch (ext)
            {
                case ".pdf":
                    // Implement PDF export
                    break;
                case ".rtf":
                    File.WriteAllText(fileName, content);
                    break;
                default:
                    File.WriteAllText(fileName, content);
                    break;
            }
        }

        // =============================================================
        // Opens print dialog for selected note.
        // =============================================================
        private void PrintCurrentNote()
        {
            try
            {
                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                var selectedNote = noteControl?.GetSelectedNote();
                if (selectedNote == null) return;

                using (PrintDialog pd = new PrintDialog())
                {
                    if (pd.ShowDialog() == DialogResult.OK)
                    {
                        Notifications.Notify("Document sent to printer", this, NotificationType.Info);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error printing note: {ex.Message}");
            }
        }

        // =============================================================
        // Sorts displayed notes by field and direction.
        // =============================================================
        private void SortNotes(string field, bool ascending)
        {
            var control = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (control == null) return;

            var notes = control.GetNotes();
            var sortedNotes = GetSortedNoteItems(notes, field, ascending);

            control.SetNotes(sortedNotes.ToList());
            control.RefreshDisplay(control.CurrentViewMode);

            string direction = ascending ? "ascending" : "descending";
            Notifications.Notify($"Notes sorted by {field} in {direction} order", this, NotificationType.Warning);
        }

        // =============================================================
        // Sorts note items based on field and direction.
        // =============================================================
        private IOrderedEnumerable<NotesDisplayControl.NoteItem> GetSortedNoteItems(List<NotesDisplayControl.NoteItem> notes, string field, bool ascending)
        {
            switch (field.ToLower())
            {
                case "title":
                    return ascending ? notes.OrderBy(n => n.Title) : notes.OrderByDescending(n => n.Title);
                case "date":
                    return ascending ? notes.OrderBy(n => n.CreatedDate) : notes.OrderByDescending(n => n.CreatedDate);
                case "category":
                    return ascending ? notes.OrderBy(n => n.Category) : notes.OrderByDescending(n => n.Category);
                default:
                    throw new ArgumentException("Invalid sort field");
            }
        }

        // =============================================================
        // Handles sort by function for menu items.
        // =============================================================
        private void SortByFunc(object sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            menuItem_Click(sender, e);
            if (item == null) return;

            SortByThatItems sortEnum;
            if (int.TryParse(item.Tag?.ToString(), out int sortBy))
                sortEnum = (SortByThatItems)sortBy;
            else if (!Enum.TryParse(item.Tag?.ToString(), true, out sortEnum))
                sortEnum = SortByThatItems.Title;

            SyncCheckedItems(sortEnum);

            Utilities.UseSortBy.SortByThat = (int)sortEnum;
            LoadNotesAsync(sortEnum);
        }

        // =============================================================
        // Synchronizes checked items for sort by.
        // =============================================================
        private void SyncCheckedItems(SortByThatItems selected)
        {
            var allMenus = new[] { toolSortByMainStrip, toolSortBy };

            foreach (var menu in allMenus)
            {
                foreach (ToolStripMenuItem item in menu.DropDownItems)
                {
                    item.Checked =
                        item.Tag?.ToString() == ((int)selected).ToString() ||
                        item.Tag?.ToString()?.Equals(selected.ToString(), StringComparison.OrdinalIgnoreCase) == true;
                }
            }
        }

        // =============================================================
        // Handles ascending/descending sort toggle.
        // =============================================================
        private void toolAscenOrDescen_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(sender is ToolStripMenuItem clickedItem)) return;

                UseSortBy.SortTybe = clickedItem;

                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                if (noteControl == null) return;

                var currentNotes = noteControl.GetNotes();
                if (currentNotes == null || !currentNotes.Any()) return;

                bool currentIsAsc = clickedItem.Tag is bool b ? b : true;
                bool newIsAsc = !currentIsAsc;

                clickedItem.Tag = newIsAsc;
                string sortField = DetermineSortByField();
                clickedItem.Text = $"{(newIsAsc ? "🔼 Asc" : "🔽 Desc")} {sortField}";

                var sortedNotes = sortField switch
                {
                    "Title" => newIsAsc
                        ? currentNotes.OrderBy(n => n.Title, StringComparer.OrdinalIgnoreCase).ToList()
                        : currentNotes.OrderByDescending(n => n.Title, StringComparer.OrdinalIgnoreCase).ToList(),

                    "Category" => newIsAsc
                        ? currentNotes.OrderBy(n => n.Category ?? "").ToList()
                        : currentNotes.OrderByDescending(n => n.Category ?? "").ToList(),

                    "Date Created" => newIsAsc
                        ? currentNotes.OrderBy(n => n.CreatedDate).ToList()
                        : currentNotes.OrderByDescending(n => n.CreatedDate).ToList(),

                    "Content Size" => newIsAsc
                        ? currentNotes.OrderBy(n => n.Content?.Length ?? 0).ToList()
                        : currentNotes.OrderByDescending(n => n.Content?.Length ?? 0).ToList(),

                    _ => newIsAsc
                        ? currentNotes.OrderBy(n => n.CreatedDate).ToList()
                        : currentNotes.OrderByDescending(n => n.CreatedDate).ToList()
                };

                noteControl.SetNotes(sortedNotes);
                noteControl.RefreshDisplay(GetCurrentViewMode(), GetCurrentLayout());

                UpdateSortInfoBar();
                Notifications.Notify($"Sorted {(newIsAsc ? "ascending" : "descending")} by {sortField}", this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sort error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public int OrderNumberMethod()
        {
            int orderNum = 0;
            if (toolStripMenuItem42.Checked)
                orderNum = 4;
            else if (toolStripMenuItem36.Checked)
                orderNum = 2;
            else if (toolStripMenuItem39.Checked)
                orderNum = 3;
            else
                orderNum = 1;

            return orderNum;
        }

        // =============================================================
        // Handles view type toggle (List/Grid).
        // =============================================================
        private void toolStripMenuItem24_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item == null) return;
            int currentValue = (int)Utilities.UseSortBy.ViewType;
            int num = currentValue == 0 ? 1 : 0;
            Utilities.UseSortBy.ViewType = (ViewTypeItems)num;
            item.Tag = num.ToString();
            ViewTypeFunc(sender, e);
        }

        // =============================================================
        // Handles view mode toggle for toolbar with debug prints.
        // =============================================================
        private void toolStripMenuItem25_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            int currentNum = 1;
            try
            {
                Console.WriteLine($"Debug: Starting toolStripMenuItem25_Click - Current Tag: {item.Tag}");
                if (item.Tag != null && int.TryParse(item.Tag.ToString(), out int parsedNum))
                {
                    currentNum = parsedNum;
                }
                else
                {
                    currentNum = 1;
                }

                Console.WriteLine($"Debug: CurrentNum = {currentNum}");

                int nextNum = (currentNum + 1) % 4;

                Console.WriteLine($"Debug: NextNum = {nextNum}");

                _currentViewMode = nextNum switch
                {
                    0 => NotesDisplayControl.ViewMode.TitleOnly,
                    1 => NotesDisplayControl.ViewMode.Overview,
                    2 => NotesDisplayControl.ViewMode.Complex,
                    3 => NotesDisplayControl.ViewMode.Full,
                    _ => NotesDisplayControl.ViewMode.Overview
                };

                Console.WriteLine($"Debug: New ViewMode = {_currentViewMode}");

                UncheckAllViewModeItems();

                ToolStripMenuItem targetItem = nextNum switch
                {
                    0 => titleOnlyMenuItem,
                    1 => overviewMenuItem,
                    2 => complexMenuItem,
                    3 => fullMenuItem,
                    _ => overviewMenuItem
                };
                targetItem.Checked = true;

                // Explicit sync for viewMenuItem if exists
                if (viewMenuItem != null)
                {
                    viewMenuItem.Checked = true;  // Or update its text/icon if needed
                }

                SyncMainMenuWithCurrentViewMode();

                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                if (noteControl != null)
                {
                    var layout = GetCurrentLayout();
                    noteControl.RefreshDisplay(_currentViewMode, layout);
                }

                item.Tag = nextNum.ToString();

                Console.WriteLine($"Debug: Ended - New Tag: {item.Tag}, ViewMode: {_currentViewMode}");

                Notifications.Notify($"View mode changed to: {_currentViewMode}", this, NotificationType.Info);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug: Error in toolStripMenuItem25_Click: {ex.Message}");
                ShowErrorMessage($"Error toggling view mode: {ex.Message}");
            }
        }

        // =============================================================
        // Handles view mode function.
        // =============================================================
        public void ViewModeFunc(object sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            if (toolStripMenuItem14.Checked)
                UseSortBy.ViewType = (ViewTypeItems)0;
            else
                UseSortBy.ViewType = (ViewTypeItems)1;
        }

        // =============================================================
        // Handles view type function.
        // =============================================================
        private void ViewTypeFunc(object sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            string tagValue = item.Tag.ToString().ToLower();
            int newViewType;
            if (tagValue.Contains("list") || tagValue == "0")
            {
                newViewType = 0;
                toolStripMenuItem15.Checked = false;
                toolStripMenuItem14.Checked = true;
            }
            else if (tagValue.Contains("grid") || tagValue == "1")
            {
                newViewType = 1;
                toolStripMenuItem15.Checked = true;
                toolStripMenuItem14.Checked = false;
            }
            else
            {
                newViewType = 0;
                System.Diagnostics.Debug.WriteLine($"Invalid ViewType Tag: {tagValue}. Using 0 (List).");
            }
            Utilities.UseSortBy.ViewType = (ViewTypeItems)newViewType;
            UpdateCurrentDisplay();
        }

        // =============================================================
        // Updates current display using ViewMode and Layout.
        // =============================================================
        private void UpdateCurrentDisplay()
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl != null)
            {
                var layout = GetCurrentLayout();
                noteControl.RefreshDisplay(_currentViewMode, layout);
            }
        }

        // =============================================================
        // Handles menu item click for checking.
        // =============================================================
        private void menuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem == null) return;

            IEnumerable<ToolStripItem> siblings = null;

            if (clickedItem.Owner is ToolStripDropDown dropDown)
            {
                siblings = dropDown.Items.Cast<ToolStripItem>();
            }
            else if (clickedItem.Owner is MenuStrip menuStrip)
            {
                siblings = menuStrip.Items.Cast<ToolStripItem>();
            }

            if (siblings != null)
            {
                foreach (var item in siblings.OfType<ToolStripMenuItem>())
                {
                    item.Checked = false;
                }
            }

            clickedItem.Checked = true;
        }

        // =============================================================
        // Handles toolbar view mode button click.
        // =============================================================
        private void toolBtnViewsMode_Click(object sender, EventArgs e)
        {
            try
            {
                // قائمة أوضاع العرض بالترتيب: TitleOnly -> Overview -> Complex -> Full
                var viewModes = new[]
                {
            NotesDisplayControl.ViewMode.TitleOnly,
            NotesDisplayControl.ViewMode.Overview,
            NotesDisplayControl.ViewMode.Complex,
            NotesDisplayControl.ViewMode.Full
        };

                // قائمة العناصر المقابلة في viewMenuItem
                var viewMenuItems = new[]
                {
            titleOnlyMenuItem,
            overviewMenuItem,
            complexMenuItem,
            fullMenuItem
        };

                // إيجاد الوضع الحالي
                int currentIndex = Array.IndexOf(viewModes, _currentViewMode);
                if (currentIndex == -1) currentIndex = 1; // Default: Overview

                // الانتقال للوضع التالي (دوري)
                int nextIndex = (currentIndex + 1) % viewModes.Length;
                _currentViewMode = viewModes[nextIndex];

                // إلغاء التحديد من جميع العناصر في viewMenuItem
                foreach (var item in viewMenuItems)
                {
                    if (item != null) item.Checked = false;
                }

                // تحديد العنصر الصحيح في viewMenuItem
                if (viewMenuItems[nextIndex] != null)
                {
                    viewMenuItems[nextIndex].Checked = true;
                }

                // تحديث العرض
                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                if (noteControl != null)
                {
                    var layout = GetCurrentLayout();
                    noteControl.RefreshDisplay(_currentViewMode, layout);
                    noteControl.Invalidate();
                    noteControl.Refresh();

                    string[] modeNames = { "Title Only", "Overview", "Complex", "Full" };
                    Notifications.Notify($"View mode: {modeNames[nextIndex]}", this, NotificationType.Info);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error toggling view mode: {ex.Message}");
            }
        }

        // =============================================================
        // Handles toolbar sort by click.
        // =============================================================
        private void toolSortBy_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem == null) return;

            var mainMenuSortItems = new Dictionary<string, ToolStripMenuItem>
            {
                { "Title", toolStripMenuItem35 },
                { "Category", toolStripMenuItem36 },
                { "Date Created", toolStripMenuItem39 },
                { "Content Size", toolStripMenuItem42 }
            };

            if (mainMenuSortItems.TryGetValue(clickedItem.Text, out var mainItem))
            {
                mainItem.Checked = true;
            }

            SortByFunc(sender, e);
        }

        // =============================================================
        // Handles main strip sort by click.
        // =============================================================
        private void toolSortByMainStrip_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem == null) return;

            var toolbarSortItems = new Dictionary<string, ToolStripMenuItem>
            {
                { "Title", toolSortByName },
                { "Category", toolSortByCategory },
                { "Date Created", toolSortByDate },
                { "Content Size", toolSortByContent }
            };

            if (toolbarSortItems.TryGetValue(clickedItem.Text, out var toolbarItem))
            {
                toolbarItem.Checked = true;
            }

            SortByFunc(sender, e);
        }

        // =============================================================
        // Handles toolStripMenuItem26 click (unused, for data seeding).
        // =============================================================
        private void toolStripMenuItem26_Click(object sender, EventArgs e)
        {
            Digital_Notes_Manager.EXS.DataSeeder obj = new EXS.DataSeeder(context, CurrentUser);
            obj.Seed();
        }

        // =============================================================
        // Handles PDF conversion click.
        // =============================================================
        private void toolConvertToPDF_Click(object sender, EventArgs e)
        {
            try
            {
                // خُد النوتس من الكنترول في المين كونتنت
                var notesDisplay = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                if (notesDisplay == null)
                {
                    MessageBox.Show("No notes display control found in Main Content.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var notes = notesDisplay.GetNotes();
                if (notes == null || !notes.Any())
                {
                    MessageBox.Show("No notes to export from the current view.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // مسار الحفظ
                string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NotesExports");
                Directory.CreateDirectory(folderPath);
                string filePath = Path.Combine(folderPath, $"Notes_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

                Document doc = new Document(PageSize.A4, 40, 40, 50, 40);
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(0, 0, 70));
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(0, 102, 204));
                var textFont = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.BLACK);
                var dateFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, BaseColor.GRAY);

                // لوجو (اختياري)
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");
                if (File.Exists(logoPath))
                {
                    Image logo = Image.GetInstance(logoPath);
                    logo.Alignment = Element.ALIGN_CENTER;
                    logo.ScaleAbsoluteWidth(80);
                    logo.ScaleAbsoluteHeight(80);
                    doc.Add(logo);
                }

                // العنوان
                Paragraph title = new Paragraph("Digital Notes Manager - Notes Report", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingBefore = 5,
                    SpacingAfter = 5
                };
                doc.Add(title);

                doc.Add(new Paragraph($"Generated on {DateTime.Now:dddd, dd MMMM yyyy}", dateFont)
                {
                    Alignment = Element.ALIGN_CENTER
                });

                doc.Add(new Paragraph(" "));
                doc.Add(new LineSeparator(1f, 100f, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, -1));
                doc.Add(new Paragraph(" "));

                // 📝 النوتس
                foreach (var note in notes)
                {
                    PdfPTable card = new PdfPTable(1)
                    {
                        WidthPercentage = 100,
                        SpacingBefore = 10f,
                        SpacingAfter = 10f
                    };

                    PdfPCell headerCell = new PdfPCell(new Phrase("📝 " + note.Title, headerFont))
                    {
                        Border = Rectangle.NO_BORDER,
                        BackgroundColor = new BaseColor(230, 240, 255),
                        Padding = 8,
                    };
                    card.AddCell(headerCell);

                    PdfPCell dateCell = new PdfPCell(new Phrase($"Created: {note.CreatedDate:yyyy-MM-dd HH:mm}", dateFont))
                    {
                        Border = Rectangle.NO_BORDER,
                        BackgroundColor = new BaseColor(245, 245, 245),
                        PaddingLeft = 8,
                        PaddingBottom = 5,
                    };
                    card.AddCell(dateCell);

                    string content = note.Content;
                    if (content.Contains("{\\rtf"))
                    {
                        using (var rtb = new System.Windows.Forms.RichTextBox())
                        {
                            rtb.Rtf = content;
                            content = rtb.Text;
                        }
                    }

                    PdfPCell bodyCell = new PdfPCell(new Phrase(content.Trim(), textFont))
                    {
                        BorderColor = new BaseColor(220, 220, 220),
                        BackgroundColor = new BaseColor(255, 255, 255),
                        Padding = 10,
                    };
                    card.AddCell(bodyCell);

                    doc.Add(card);
                }

                doc.Close();

                // ✅ رسالة بخيارين: Open Folder أو OK
                DialogResult result = MessageBox.Show(
                    $"✅ PDF created successfully!\n\nPath:\n{filePath}\n\nDo you want to open the folder?",
                    "Export Completed",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (result == DialogResult.Yes)
                {
                    Process.Start("explorer.exe", folderPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error generating PDF:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============================================================
        // Unchecks all view mode items in toolbar and main menu.
        // =============================================================
        private void UncheckAllViewModeItems()
        {
            titleOnlyMenuItem.Checked = false;
            overviewMenuItem.Checked = false;
            complexMenuItem.Checked = false;
            fullMenuItem.Checked = false;

            titleOnlyMenuItem.Checked = false;
            overviewMenuItem.Checked = false;
            complexMenuItem.Checked = false;
            fullMenuItem.Checked = false;
        }

        // =============================================================
        // Syncs main menu with current ViewMode property.
        // =============================================================
        private void SyncMainMenuWithCurrentViewMode()
        {
            UncheckAllViewModeItems();

            switch (_currentViewMode)
            {
                case NotesDisplayControl.ViewMode.TitleOnly:
                    titleOnlyMenuItem.Checked = true;
                    titleOnlyMenuItem.Checked = true;
                    break;
                case NotesDisplayControl.ViewMode.Overview:
                    overviewMenuItem.Checked = true;
                    overviewMenuItem.Checked = true;
                    break;
                case NotesDisplayControl.ViewMode.Complex:
                    complexMenuItem.Checked = true;
                    complexMenuItem.Checked = true;
                    break;
                case NotesDisplayControl.ViewMode.Full:
                    fullMenuItem.Checked = true;
                    fullMenuItem.Checked = true;
                    break;
                default:
                    overviewMenuItem.Checked = true;
                    overviewMenuItem.Checked = true;
                    break;
            }
        }


        private void userProfilePanel_Paint(object sender, PaintEventArgs e)
        {
            // إذا كان فيه صورة محفوظة للمستخدم وموجودة على الجهاز
            if (!string.IsNullOrEmpty(CurrentUser.ImagePath) && File.Exists(CurrentUser.ImagePath))
            {
                try
                {
                    using (var original = new Bitmap(CurrentUser.ImagePath))
                    {
                        // === 1. تصحيح اتجاه الصورة بناءً على EXIF (مهم لصور الموبايل) ===
                        const int ExifOrientationId = 0x0112;
                        if (original.PropertyIdList.Contains(ExifOrientationId))
                        {
                            var prop = original.GetPropertyItem(ExifOrientationId);
                            int orientation = prop.Value[0];

                            switch (orientation)
                            {
                                case 3: original.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                                case 6: original.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                                case 8: original.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
                            }
                        }

                        // === 2. قص الصورة لتكون دائرية ===
                        int size = Math.Min(original.Width, original.Height);
                        using (Bitmap circularImage = new Bitmap(size, size))
                        {
                            using (Graphics g = Graphics.FromImage(circularImage))
                            {
                                g.SmoothingMode = SmoothingMode.AntiAlias;
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                                using (GraphicsPath path = new GraphicsPath())
                                {
                                    path.AddEllipse(0, 0, size, size);
                                    g.SetClip(path);
                                    g.DrawImage(original, 0, 0, size, size);
                                }

                                // === 3. تعيين الصورة الدائرية كخلفية للـ Panel ===
                                userProfilePanel.BackgroundImage = (Bitmap)circularImage.Clone();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // لو حصل خطأ في تحميل الصورة، نستخدم الصورة الافتراضية
                    System.Diagnostics.Debug.WriteLine($"Error loading user image: {ex.Message}");
                    DrawDefaultCircularImage();
                }
            }
            else
            {
                // لو مفيش صورة → نستخدم الصورة الافتراضية
                DrawDefaultCircularImage();
            }

            // === 4. ضبط طريقة عرض الصورة (Zoom لتكون في المنتصف ومناسبة) ===
            userProfilePanel.BackgroundImageLayout = ImageLayout.Zoom;
        }

        private void DrawDefaultCircularImage()
        {
            Bitmap defaultImage = Properties.Resources.default_user; // تأكد إن الصورة موجودة في Resources
            int size = Math.Min(defaultImage.Width, defaultImage.Height);

            using (Bitmap circularDefault = new Bitmap(size, size))
            {
                using (Graphics g = Graphics.FromImage(circularDefault))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddEllipse(0, 0, size, size);
                        g.SetClip(path);
                        g.DrawImage(defaultImage, 0, 0, size, size);
                    }

                    userProfilePanel.BackgroundImage = (Bitmap)circularDefault.Clone();
                }
            }
        }

        private void toolSortBy_Click_1(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem27_Click(object sender, EventArgs e)
        {
            EXS.DataSeeder_V2 objv2 = new EXS.DataSeeder_V2(context, CurrentUser);
            objv2.Seed();
            EXS.DataSeeder_V3 objv3 = new EXS.DataSeeder_V3(context, CurrentUser);
            objv3.Seed();
        }
    }
}