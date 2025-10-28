using Digital_Notes_Manager.Models;
using Digital_Notes_Manager.MyControllers;
using Digital_Notes_Manager.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Digital_Notes_Manager.MyControllers.NotesDisplayControl;
using User = Digital_Notes_Manager.Models.User;

namespace Digital_Notes_Manager
{
    public partial class MainForm_Dashboard : Form
    {
        // -------------------------------------------------------------
        // Private fields used for data context and user management.
        // -------------------------------------------------------------
        private DigitalNotesManagerSystemDBContext context;
        private User CurrentUser;
        private ToolStripMenuItem name;
        private ToolStripMenuItem emial;
        // ---------------------------------------------------------------------------
        // Public Property For All Sort Or Search By Controller For UseSortBy Class
        // ---------------------------------------------------------------------------
        NotesDisplayControl noteControl;
        // =============================================================
        // Constructor: MainForm_Dashboard(User user, string message)
        // -------------------------------------------------------------
        // Initializes the main dashboard with a user instance and
        // displays a welcome notification message.
        // =============================================================
        public MainForm_Dashboard(User user, string message) : this()
        {
            try
            {
                DisplayWelcomeNotification(message, user.Name);
                CurrentUser = user;
                InitializeDashboardComponents();
                LoadNotes();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error initializing dashboard: {ex.Message}");
            }
            btnSidebarToggle.Click += ToggleSidebar;
        }

        /// <summary>
        /// Displays a welcome notification for the user.
        /// </summary>
        /// <param name="message">The base message.</param>
        /// <param name="userName">The user's name.</param>
        private void DisplayWelcomeNotification(string message, string userName)
        {
            Notifications.Notify(message + userName, this, NotificationType.Success);
        }

        /// <summary>
        /// Initializes the dashboard's logic and UI sections.
        /// </summary>
        private void InitializeDashboardComponents()
        {
            InitializeMenuLogic();
            InitializeSidebarLogic();
            InitializeUserProfileLogic();
        }

        /// <summary>
        /// Shows an error message in a dialog box.
        /// </summary>
        /// <param name="message">The error message to display.</param>
        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // =============================================================
        // Default Constructor: MainForm_Dashboard()
        // -------------------------------------------------------------
        // Initializes the form, database context, event handlers, and
        // loads a placeholder note display.
        // =============================================================
        public MainForm_Dashboard()
        {
            InitializeComponent();
            InitializeEventHandlers();
            Utilities.UseSortBy.mainContentPanel = mainContentPanel;
            context = new DigitalNotesManagerSystemDBContext();
            InitializeNotesDisplayControl();
            ConfigureSidebarTimer();
        }

        /// <summary>
        /// Initializes the notes display control and adds it to the main panel.
        /// </summary>
        private void InitializeNotesDisplayControl()
        {
            noteControl = new NotesDisplayControl();
            mainContentPanel.Controls.Clear();
            mainContentPanel.Controls.Add(noteControl);
            noteControl.Dock = DockStyle.Fill;
            // Attach event handlers for edit and delete
            noteControl.OnEditNote += OnEditNote;
            noteControl.OnDeleteNote += OnDeleteNote;
        }


        /// <summary>
        /// معالج حدث تعديل الملاحظة عند النقر على زر التعديل في NotesDisplayControl.
        /// </summary>
        /// <param name="sender">المرسل (NotesDisplayControl).</param>
        /// <param name="noteId">معرف الملاحظة المراد تعديلها.</param>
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

        /// <summary>
        /// معالج حدث حذف الملاحظة عند النقر على زر الحذف في NotesDisplayControl.
        /// </summary>
        /// <param name="sender">المرسل (NotesDisplayControl).</param>
        /// <param name="noteId">معرف الملاحظة المراد حذفها.</param>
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
        /// <summary>
        /// Configures the timer for sidebar animation.
        /// </summary>
        private void ConfigureSidebarTimer()
        {
            TimerToggleSidebar.Interval = 15;
            TimerToggleSidebar.Tick += TimerToggleSidebar_Tick;
        }

        // =============================================================
        // Method: LoadNotes()
        // -------------------------------------------------------------
        // Loads all notes related to the logged-in user and displays them.
        // =============================================================
        private void LoadNotes(SortByThatItems? sortType = null)
        {
            try
            {
                PrepareMainContentForNotes();
                var notes = GetSortedNotes(sortType);
                var noteItems = ConvertNotesToDisplayItems(notes);
                DisplayNotes(noteItems);
                UpdateSidebarButtonColors(btnNotes);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading notes: {ex.Message}");
            }
        }

        /// <summary>
        /// Prepares the main content panel for displaying notes.
        /// </summary>
        private void PrepareMainContentForNotes()
        {
            mainContentPanel.Controls.Clear();
            mainContentPanel.Controls.Add(noteControl);
            noteControl.Dock = DockStyle.Fill;
            noteControl.Padding = new Padding(10, 50, 10, 0);
        }

        /// <summary>
        /// Retrieves sorted notes from the database or fallback query.
        /// </summary>
        /// <param name="sortType">The sorting type.</param>
        /// <returns>List of notes.</returns>
        private List<Note> GetSortedNotes(SortByThatItems? sortType)
        {
            try
            {
                var sortedNotes = UseSortBy.SortBy(context, sortType);
                if (sortedNotes == null || sortedNotes.Count == 0)
                {
                    return context.Notes
                        .Include(n => n.Category)
                        .Where(n => n.UserId == CurrentUser.Id)
                        .OrderByDescending(n => n.CreatedDate)
                        .ToList();
                }
                return sortedNotes.Where(n => n.UserId == CurrentUser.Id).ToList();
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error retrieving sorted notes: {e.Message}");
                throw new Exception("Error retrieving sorted notes.");
            }
        }

        /// <summary>
        /// Converts notes to display items for the UI.
        /// </summary>
        /// <param name="notes">List of notes.</param>
        /// <returns>List of note display items.</returns>
        private List<NotesDisplayControl.NoteItem> ConvertNotesToDisplayItems(List<Note> notes)
        {
            return notes.Select(n => new NotesDisplayControl.NoteItem
            {
                Id = n.Id, // Ensure NoteId is set for edit/delete functionality
                Title = n.Title,
                Category = n.Category?.Name ?? "Uncategorized",
                Content = n.ContentRtf,
                CreatedDate = n.CreatedDate
            }).ToList();
        }

        /// <summary>
        /// Sets and refreshes the display of notes in the control.
        /// </summary>
        /// <param name="noteItems">List of note items.</param>
        private void DisplayNotes(List<NotesDisplayControl.NoteItem> noteItems)
        {
            noteControl.SetNotes(noteItems);
            // Use the current view mode and layout
            var viewMode = GetCurrentViewMode();
            var layout = GetCurrentLayout();
            noteControl.RefreshDisplay(viewMode, layout);
        }

        /// <summary>
        /// يحصل على وضع العرض الحالي (ViewMode) بناءً على العناصر المحددة.
        /// </summary>
        private NotesDisplayControl.ViewMode GetCurrentViewMode()
        {
            if (toolStripMenuItem31.Checked || titleOnlyMenuItem.Checked)
                return NotesDisplayControl.ViewMode.TitleOnly;  // 0
            if (toolStripMenuItem32.Checked || overviewMenuItem.Checked)
                return NotesDisplayControl.ViewMode.Overview;  // 1
            if (toolStripMenuItem33.Checked || complexMenuItem.Checked)
                return NotesDisplayControl.ViewMode.Complex;  // 2
            if (toolStripMenuItem34.Checked || fullMenuItem.Checked)
                return NotesDisplayControl.ViewMode.Full;  // 3
            return NotesDisplayControl.ViewMode.Overview;  // افتراضي: 1
        }
        /// <summary>
        /// يحصل على التخطيط الحالي (DisplayLayout) بناءً على ViewType (int).
        /// </summary>
        private NotesDisplayControl.DisplayLayout GetCurrentLayout()
        {
            int viewTypeInt = (int)Utilities.UseSortBy.ViewType;  // حوّل لـ int لو enum
            return viewTypeInt == 0 ? NotesDisplayControl.DisplayLayout.List : NotesDisplayControl.DisplayLayout.Grid;
        }
        // =============================================================
        // Method: InitializeEventHandlers()
        // -------------------------------------------------------------
        // Binds all menu and toolbar click events to their appropriate
        // handlers for sorting, viewing, and profile interaction.
        // =============================================================
        private void InitializeEventHandlers()
        {
            userProfilePanel.Click += HandleUserProfilePanelClick;
            AttachSortOrderToggleHandlers();
            AttachViewModeHandlers();
            AttachViewTypeHandlers();
            AttachSortOrderHandlers();
        }

        /// <summary>
        /// Handles the click on the user profile panel to show the menu.
        /// </summary>
        private void HandleUserProfilePanelClick(object s, EventArgs e)
        {
            var menuLocation = userProfilePanel.PointToScreen(new Point(0, userProfilePanel.Height));
            userProfileMenu.Show(menuLocation);
        }

        /// <summary>
        /// Attaches handlers for sort order toggle.
        /// </summary>
        private void AttachSortOrderToggleHandlers()
        {
            foreach (var item in new[] { toolSortOrderMenuItem, toolAscenOrDescen })
                item.Click += SortOrderToggle_Click;
        }

        /// <summary>
        /// Attaches handlers for view mode selection.
        /// </summary>
        private void AttachViewModeHandlers()
        {
            AddClickHandlers(ViewMode_Click,
                titleOnlyMenuItem, overviewMenuItem, complexMenuItem, fullMenuItem,
                toolStripMenuItem31, toolStripMenuItem32, toolStripMenuItem33, toolStripMenuItem34,
                toolTitleOnlyMenuItem, toolOverviewMenuItem, toolComplexMenuItem, toolFullMenuItem);
        }

        /// <summary>
        /// Attaches handlers for view type selection (list or grid).
        /// </summary>
        private void AttachViewTypeHandlers()
        {
            AddClickHandlers(ViewType_Click,
                listViewMenuItem, gridViewMenuItem,
                toolStripMenuItem14, toolStripMenuItem15,
                toolListViewMenuItem, toolGridViewMenuItem,
                toolStripMenuItem20, toolStripMenuItem21);
        }

        /// <summary>
        /// Attaches handlers for specific sort order selections.
        /// </summary>
        private void AttachSortOrderHandlers()
        {
            AddClickHandlers(SortOrder_Click,
                titleAscMenuItem, titleDescMenuItem, categoryAscMenuItem, categoryDescMenuItem,
                dateAscMenuItem, dateDescMenuItem, sizeAscMenuItem, sizeDescMenuItem,
                toolAscenOrDescen);
        }

        // ====================================================================
        // 1. Tool Sort Menu Click Handler
        // --------------------------------------------------------------------
        // Handles user interactions when selecting a sorting option from the
        // toolbar dropdown. Displays which option was clicked.
        // ====================================================================
        private void toolSortByToolMenu_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem != null)
            {
                MessageBox.Show($"You clicked: {clickedItem.Text}");
            }
        }

        // ====================================================================
        // 2. Toggle Sort Order (Ascending / Descending)
        // --------------------------------------------------------------------
        // Handles switching between ascending and descending order for sorting.
        // Synchronizes both main menu and toolbar indicators.
        // ====================================================================
        private void SortOrderToggle_Click(object sender, EventArgs e)
        {
            var item = sender as ToolStripMenuItem;
            if (item == null) return;
            bool isAsc = bool.Parse(item.Tag.ToString());
            UpdateSortOrderItems(isAsc);
            UpdateSortInfoBar();
        }

        /// <summary>
        /// Updates the sort order menu items with new text and tag.
        /// </summary>
        /// <param name="isAsc">True for ascending, false for descending.</param>
        private void UpdateSortOrderItems(bool isAsc)
        {
            // Determine the current sort field based on which item is checked in toolSortBy menu
            string sortField = DetermineSortByField();
            // If no specific field is checked, just reverse the current order
            if (string.IsNullOrEmpty(sortField) || sortField == "Unknown")
            {
                ReverseCurrentOrder();
                return;
            }
            // Uncheck all sort order items first
            UncheckAllSortOrderItems();
            // Set the appropriate asc/desc item as checked based on isAsc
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
            // Pull data from mainContentPanel via NotesDisplayControl
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl == null) return;
            var currentNotes = noteControl.GetNotes();
            if (currentNotes == null || !currentNotes.Any()) return;
            // Sort the notes based on the field and direction
            var sortedNotes = SortNoteItems(currentNotes, sortField, isAsc);
            // Update the display
            noteControl.SetNotes(sortedNotes);
            // Get current view mode and layout
            var currentViewMode = GetCurrentViewMode();
            var currentLayout = GetCurrentLayout();
            noteControl.RefreshDisplay(currentViewMode, currentLayout);
            // Update info bar
            UpdateSortInfoBar();
        }

        /// <summary>
        /// Unchecks all sort order menu items.
        /// </summary>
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

        /// <summary>
        /// Reverses the current order if no specific field is checked.
        /// </summary>
        private void ReverseCurrentOrder()
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl == null) return;
            var currentNoteItems = noteControl.GetNotes();
            if (currentNoteItems == null || !currentNoteItems.Any()) return;
            // Reverse the list (simple toggle of current order)
            var reversedItems = currentNoteItems.AsEnumerable().Reverse().ToList();
            noteControl.SetNotes(reversedItems);
            // Get current view mode and layout
            var currentViewMode = GetCurrentViewMode();
            var currentLayout = GetCurrentLayout();
            noteControl.RefreshDisplay(currentViewMode, currentLayout);
            // Toggle the sort order indicator
            bool currentIsAsc = toolSortOrderMenuItem.Tag?.ToString() == "Ascending";
            toolSortOrderMenuItem.Tag = currentIsAsc ? "Descending" : "Ascending";
            toolAscenOrDescen.Tag = !currentIsAsc;
            toolAscenOrDescen.Text = currentIsAsc ? "🔽 Desc" : "🔼 Asc";
        }

        /// <summary>
        /// Sorts note items based on field and ascending flag.
        /// </summary>
        /// <param name="noteItems">List of note items.</param>
        /// <param name="field">Sort field.</param>
        /// <param name="ascending">True for ascending.</param>
        /// <returns>Sorted list.</returns>
        private List<NotesDisplayControl.NoteItem> SortNoteItems(List<NotesDisplayControl.NoteItem> noteItems, string field, bool ascending)
        {
            return field switch
            {
                "Title" => ascending ? noteItems.OrderBy(n => n.Title).ToList() : noteItems.OrderByDescending(n => n.Title).ToList(),
                "Category" => ascending ? noteItems.OrderBy(n => n.Category).ToList() : noteItems.OrderByDescending(n => n.Category).ToList(),
                "Date Created" => ascending ? noteItems.OrderBy(n => n.CreatedDate).ToList() : noteItems.OrderByDescending(n => n.CreatedDate).ToList(),
                "Content Size" => ascending ? noteItems.OrderBy(n => n.Content?.Length ?? 0).ToList() : noteItems.OrderByDescending(n => n.Content?.Length ?? 0).ToList(),
                _ => noteItems // Fallback to no sort
            };
        }


        /// <summary>
        /// معالج تغيير ViewMode (مثل Title Only).
        /// </summary>
        private void ViewMode_Click(object sender, EventArgs e)
        {
            var clicked = sender as ToolStripMenuItem;
            if (clicked == null) return;
            SynchronizeViewModeChecks(clicked);
            UpdateCurrentDisplay();  // حدّث العرض مع Layout الحالي
        }

        /// <summary>
        /// Synchronizes the checked state for view mode menu items.
        /// </summary>
        /// <param name="clicked">The clicked menu item.</param>
        private void SynchronizeViewModeChecks(ToolStripMenuItem clicked)
        {
            var allModes = new[]
            {
                titleOnlyMenuItem, overviewMenuItem, complexMenuItem, fullMenuItem,
                toolStripMenuItem31, toolStripMenuItem32, toolStripMenuItem33, toolStripMenuItem34
            };
            foreach (var i in allModes) i.Checked = false;
            foreach (var i in allModes.Where(i => i.Text == clicked.Text))
                i.Checked = true;
        }

        // ====================================================================
        // 4. View Type Switching (List / Grid)
        // --------------------------------------------------------------------
        // Handles toggling between different viewing types like list view or
        // grid view, ensuring both main and toolbar menus are synchronized.
        // ====================================================================
        /// <summary>
        /// معالج تغيير ViewType (List/Grid).
        /// </summary>
        private void ViewType_Click(object sender, EventArgs e)
        {
            var clicked = sender as ToolStripMenuItem;
            if (clicked == null) return;
            SynchronizeViewTypeChecks(clicked);
            UpdateCurrentDisplay();  // حدّث العرض مع ViewMode الحالي
        }
        /// <summary>
        /// Synchronizes the checked state for view type menu items.
        /// </summary>
        /// <param name="clicked">The clicked menu item.</param>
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

        // ====================================================================
        // 5. Sort Order (Choose Asc/Desc)
        // --------------------------------------------------------------------
        // Called when user explicitly selects ascending or descending order
        // from the dropdown menu.
        // ====================================================================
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

        /// <summary>
        /// Unchecks all sibling menu items in a dropdown.
        /// </summary>
        /// <param name="parent">The parent menu item.</param>
        private void UncheckSiblingItems(ToolStripMenuItem parent)
        {
            foreach (ToolStripMenuItem i in parent.DropDownItems)
                i.Checked = false;
        }

        // ====================================================================
        // 5. Parent Sort By (auto Asc)
        // -------------------------------------------------------------
        // When user clicks a parent sort menu (Title, Category, etc.),
        // automatically applies ascending sort by default.
        // ====================================================================
        private void SortByParent_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item && item.DropDownItems.Count > 0)
                SortOrder_Click(item.DropDownItems[0], EventArgs.Empty);
        }

        // ====================================================================
        // 6. Toolbar Sort Buttons
        // -------------------------------------------------------------
        // Handles sorting actions triggered by toolbar buttons.
        // Automatically chooses ascending order for each type.
        // ====================================================================
        private void SortByToolMenu_Click(object sender, EventArgs e)
        {
            var name = (sender as ToolStripMenuItem)?.Name ?? "";
            ApplyToolbarSort(name);
        }

        /// <summary>
        /// Applies sorting based on toolbar button name.
        /// </summary>
        /// <param name="name">The name of the button.</param>
        private void ApplyToolbarSort(string name)
        {
            if (name.Contains("Title")) SortOrder_Click(titleAscMenuItem, EventArgs.Empty);
            else if (name.Contains("Category")) SortOrder_Click(categoryAscMenuItem, EventArgs.Empty);
            else if (name.Contains("Date")) SortOrder_Click(dateAscMenuItem, EventArgs.Empty);
            else if (name.Contains("Size") || name.Contains("Content")) SortOrder_Click(sizeAscMenuItem, EventArgs.Empty);
        }

        // ====================================================================
        // 7. Info Bar Update
        // -------------------------------------------------------------
        // Updates the status label (lblSortInfo) to reflect
        // the current sort field and order.
        // ====================================================================
        private void UpdateSortInfoBar()
        {
            string sortBy = DetermineSortByField();
            string sortOrder = toolSortOrderMenuItem.Tag?.ToString() ?? "Ascending";
            lblSortInfo.Text = $"Sorted by: {sortBy} ({sortOrder})";
        }

        /// <summary>
        /// Determines the current sort by field based on checked menu items.
        /// </summary>
        /// <returns>The sort by field name.</returns>
        private string DetermineSortByField()
        {
            if (titleAscMenuItem.Checked || titleDescMenuItem.Checked)
                return "Title";
            if (categoryAscMenuItem.Checked || categoryDescMenuItem.Checked)
                return "Category";
            if (dateAscMenuItem.Checked || dateDescMenuItem.Checked)
                return "Date Created";
            if (sizeAscMenuItem.Checked || sizeDescMenuItem.Checked)
                return "Content Size";
            return "Unknown";
        }

        // ==========================================================================
        // Timer for smooth sidebar toggle animation
        // ==========================================================================
        private int SidebarTargetWidth;
        private const int SidebarCollapsedWidth = 80;
        private const int SidebarExpandedWidth = 180;
        private const int SidebarStep = 10; // pixels per tick

        // ==========================================================================
        // Event: Sidebar Toggle Button Click
        // ==========================================================================
        private void ToggleSidebar(object sender, EventArgs e)
        {
            SetSidebarTargetWidth();
            TimerToggleSidebar.Start();
        }

        // ==========================================================================
        // Set the target width for sidebar based on current state
        // ==========================================================================
        private void SetSidebarTargetWidth()
        {
            SidebarTargetWidth = sidebarPanel.Width > SidebarCollapsedWidth
                                 ? SidebarCollapsedWidth
                                 : SidebarExpandedWidth;
        }

        // ==========================================================================
        // Timer Tick: Animate sidebar width gradually
        // ==========================================================================
        private void TimerToggleSidebar_Tick(object sender, EventArgs e)
        {
            AnimateSidebarWidth();
            AdjustSidebarButtons();
        }

        // ==========================================================================
        // Animate sidebar width smoothly towards target
        // ==========================================================================
        private void AnimateSidebarWidth()
        {
            int smoothStep = 10;
            if (sidebarPanel.Width < SidebarTargetWidth)
            {
                sidebarPanel.Width += smoothStep;
                if (sidebarPanel.Width >= SidebarTargetWidth)
                    sidebarPanel.Width = SidebarTargetWidth;
            }
            else if (sidebarPanel.Width > SidebarTargetWidth)
            {
                sidebarPanel.Width -= smoothStep;
                if (sidebarPanel.Width <= SidebarTargetWidth)
                    sidebarPanel.Width = SidebarTargetWidth;
            }
            else
            {
                TimerToggleSidebar.Stop();
            }
        }

        // ==========================================================================
        // Adjust buttons inside sidebar based on collapsed state
        // ==========================================================================
        private void AdjustSidebarButtons()
        {
            bool isCollapsed = sidebarPanel.Width <= SidebarCollapsedWidth;
            foreach (Control ctrl in sidebarPanel.Controls)
            {
                if (ctrl is Button btn && btn != btnSidebarToggle)
                {
                    btn.Width = sidebarPanel.Width;
                    btn.TextAlign = isCollapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                    btn.Text = GetOriginalButtonText(btn.Name);
                }
            }
        }

        // ==========================================================================
        // Helper method to restore button texts
        // ==========================================================================
        private string GetOriginalButtonText(string btnName)
        {
            return btnName switch
            {
                "btnNotes" => "📝 MyNotes",
                "btnCategories" => "📁 Categories",
                "btnTasks" => "📅 Tasks",
                "btnSearch" => "🔍 Search",
                "btnSettings" => "⚙️ Settings",
                "btnLogout" => "🚪 Logout",
                _ => ""
            };
        }

        // ====================================================================
        // نافذة التحكم (Minimize / Maximize / Close)
        // ====================================================================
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

        // ====================================================================
        // Helper Method: AddClickHandlers()
        // -------------------------------------------------------------
        // Efficiently attaches the same click handler to multiple
        // ToolStripMenuItem controls.
        // ====================================================================
        private void AddClickHandlers(EventHandler handler, params ToolStripMenuItem[] items)
        {
            foreach (var item in items.Where(i => i != null))
                item.Click += handler;
        }

        // ====================================================================
        // Menu Item Events (DropDown Opening / Closing)
        // -------------------------------------------------------------
        // Changes text color to improve visibility when menu opens or closes.
        // ====================================================================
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

        // ====================================================================
        // User Profile Picture - Context Menu
        // -------------------------------------------------------------
        // Displays user menu below the profile picture when clicked.
        // ====================================================================
        private void UserProfilePicture_Click(object sender, EventArgs e)
        {
            var screenPoint = userProfilePicture.PointToScreen(
                new Point(userProfilePicture.Width - userProfileMenu.Width, userProfilePicture.Height)
            );
            userProfileMenu.Show(screenPoint);
        }

        // ====================================================================
        // OnLoad Override
        // -------------------------------------------------------------
        // Customizes profile picture to circular shape and initializes
        // profile menu items (My Account, Change Photo, Sign Out).
        // ====================================================================
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            MakeProfilePictureCircular();
            InitializeUserProfileMenuItems();
        }

        /// <summary>
        /// Makes the user profile picture circular.
        /// </summary>
        private void MakeProfilePictureCircular()
        {
            if (userProfilePicture.Width > 0 && userProfilePicture.Height > 0)
            {
                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddEllipse(0, 0, userProfilePicture.Width - 1, userProfilePicture.Height - 1);
                userProfilePicture.Region = new Region(gp);
            }
        }

        /// <summary>
        /// Initializes the user profile dropdown menu items.
        /// </summary>
        private void InitializeUserProfileMenuItems()
        {
            myAccountMenuItem.Text = "My Account";
            changePhotoMenuItem.Text = "Change Photo";
            signOutMenuItem.Text = "Sign Out";
            userProfileMenu.Items.AddRange(new ToolStripItem[]
            {
                myAccountMenuItem,
                changePhotoMenuItem,
                new ToolStripSeparator(),
                signOutMenuItem
            });
        }

        // ====================================================================
        // Sidebar Button: Notes
        // -------------------------------------------------------------
        // Loads notes section and updates sidebar button colors.
        // ====================================================================
        private void btnNotes_Click(object sender, EventArgs e)
        {
            LoadNotes();
            UpdateSidebarButtonColors(btnNotes);
        }

        /// <summary>
        /// Updates the colors of sidebar buttons to highlight the selected one.
        /// </summary>
        /// <param name="selectedButton">The selected button.</param>
        private void UpdateSidebarButtonColors(Button selectedButton)
        {
            Color selectedColor = Color.FromArgb(70, 130, 180);
            Color defaultColor = Color.FromArgb(55, 55, 60);
            btnNotes.BackColor = (btnNotes == selectedButton) ? selectedColor : defaultColor;
            btnCategories.BackColor = (btnCategories == selectedButton) ? selectedColor : defaultColor;
            btnSearch.BackColor = (btnSearch == selectedButton) ? selectedColor : defaultColor;
            btnSettings.BackColor = (btnSettings == selectedButton) ? selectedColor : defaultColor;
        }

        // ====================================================================
        // LoadCategories: Main entry point to build the categories UI
        // ====================================================================
        private void LoadCategories()
        {
            mainContentPanel.Controls.Clear();
            try
            {
                Panel categoriesPanel = CreateCategoriesBasePanel();
                Button btnAddCategory = CreateAddCategoryButton();
                FlowLayoutPanel flowLayout = CreateCategoriesFlowPanel();
                AddCategoriesCards(flowLayout);
                categoriesPanel.Controls.Add(flowLayout);
                categoriesPanel.Controls.Add(btnAddCategory);
                mainContentPanel.Controls.Add(categoriesPanel);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading categories: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates the base panel for categories with header.
        /// </summary>
        /// <returns>The categories panel.</returns>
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

        /// <summary>
        /// Creates the "Add New Category" button.
        /// </summary>
        /// <returns>The add button.</returns>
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

        /// <summary>
        /// Creates the flow panel for category cards.
        /// </summary>
        /// <returns>The flow layout panel.</returns>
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

        /// <summary>
        /// Adds category cards to the flow panel.
        /// </summary>
        /// <param name="flowLayout">The flow layout panel.</param>
        private void AddCategoriesCards(FlowLayoutPanel flowLayout)
        {
            var categories = GetCategoriesWithNoteCounts();
            foreach (var categoryData in categories)
            {
                Panel categoryCard = CreateCategoryCard(categoryData.Category, categoryData.NoteCount);
                flowLayout.Controls.Add(categoryCard);
            }
        }

        /// <summary>
        /// Retrieves categories with their note counts.
        /// </summary>
        /// <returns>List of category data.</returns>
        private List<dynamic> GetCategoriesWithNoteCounts()
        {
            return context.Categories
                .Include(c => c.Notes)
                .Select(c => new
                {
                    Category = c,
                    NoteCount = c.Notes.Count(n => n.UserId == CurrentUser.Id)
                })
                .OrderByDescending(x => x.NoteCount)
                .ToList<dynamic>();
        }

        // ====================================================================
        // Categories Button Click Handler
        // -------------------------------------------------------------
        // Loads and displays all categories, then updates the UI to show
        // the Categories button as the currently selected tab.
        // ====================================================================
        private void btnCategories_Click(object sender, EventArgs e)
        {
            LoadCategories();
            UpdateSidebarButtonColors(btnCategories);
        }

        // ====================================================================
        // Create Category Card
        // -------------------------------------------------------------
        // Constructs a custom Panel control (a 'card') to display category
        // information, note count, and interaction buttons (Edit/Delete).
        // ====================================================================
        private Panel CreateCategoryCard(Category category, int noteCount)
        {
            Panel card = InitializeCategoryCardPanel();
            AddHoverEffectsToCard(card);
            AddLabelsToCategoryCard(card, category.Name, noteCount);
            AddButtonsToCategoryCard(card, category);
            card.Click += (s, e) => ShowCategoryNotes(category);
            return card;
        }

        /// <summary>
        /// Initializes the basic category card panel.
        /// </summary>
        /// <returns>The card panel.</returns>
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

        /// <summary>
        /// Adds hover effects to the category card.
        /// </summary>
        /// <param name="card">The card panel.</param>
        private void AddHoverEffectsToCard(Panel card)
        {
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(245, 245, 245);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;
        }

        /// <summary>
        /// Adds name and count labels to the category card.
        /// </summary>
        /// <param name="card">The card panel.</param>
        /// <param name="name">Category name.</param>
        /// <param name="noteCount">Note count.</param>
        private void AddLabelsToCategoryCard(Panel card, string name, int noteCount)
        {
            Label lblName = new Label { Text = name, Font = new Font("Segoe UI", 12f, FontStyle.Bold), Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleCenter };
            Label lblCount = new Label { Text = $"Notes Count: {noteCount}", Font = new Font("Segoe UI", 10f), ForeColor = Color.FromArgb(70, 130, 180), Dock = DockStyle.Top, Height = 25, TextAlign = ContentAlignment.MiddleCenter };
            card.Controls.Add(lblCount);
            card.Controls.Add(lblName);
        }

        /// <summary>
        /// Adds edit and delete buttons to the category card.
        /// </summary>
        /// <param name="card">The card panel.</param>
        /// <param name="category">The category object.</param>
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

        // ====================================================================
        // Add Category Button Click Handler
        // -------------------------------------------------------------
        // Opens a modal input dialog to get the name for a new category,
        // saves the new category to the database, and refreshes the view.
        // ====================================================================
        private void BtnAddCategory_Click(object sender, EventArgs e)
        {
            using (var inputBox = CreateInputDialog("Add New Category"))
            {
                if (inputBox.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(inputBox.Controls.OfType<TextBox>().First().Text))
                {
                    string categoryName = inputBox.Controls.OfType<TextBox>().First().Text;
                    AddNewCategory(categoryName);
                    btnCategories_Click(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Creates an input dialog form for category name.
        /// </summary>
        /// <param name="title">Dialog title.</param>
        /// <returns>The input dialog form.</returns>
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

        /// <summary>
        /// Adds a new category to the database.
        /// </summary>
        /// <param name="name">Category name.</param>
        private void AddNewCategory(string name)
        {
            var category = new Category { Name = name };
            context.Categories.Add(category);
            context.SaveChanges();
        }

        // ====================================================================
        // Edit Category Dialog Handler
        // -------------------------------------------------------------
        // Opens a modal dialog pre-filled with the current category name,
        // updates the name in the database upon confirmation, and refreshes the view.
        // ====================================================================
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

        // ====================================================================
        // Delete Category Handler
        // -------------------------------------------------------------
        // Prompts the user for confirmation and removes the specified category
        // from the database, then refreshes the view.
        // ====================================================================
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

        /// <summary>
        /// Shows a confirmation dialog for deletion.
        /// </summary>
        /// <param name="message">Confirmation message.</param>
        /// <returns>True if confirmed.</returns>
        private bool ConfirmDeletion(string message)
        {
            return MessageBox.Show(message, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // ==========================================================================
        // Method: hasNotes
        // Purpose: Checks if a given category contains any notes.
        // Parameters:
        // - category: The Category object to check for associated notes.
        // Returns:
        // - bool: true if there are notes associated with the category, false otherwise.
        // Usage:
        // This method is used before deleting a category to prevent removing a category
        // that still has notes associated with it.
        // ==========================================================================
        private bool HasNotes(Category category)
        {
            return context.Notes.Any(n => n.CategoryId == category.Id);
        }

        // ====================================================================
        // Search Button Click Handler
        // -------------------------------------------------------------
        // Initializes the search interface, including input controls,
        // a results panel, and the logic to query notes based on the
        // selected search type (Title, Content, Category, Date).
        // ====================================================================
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

        /// <summary>
        /// Initializes the search panel and controls.
        /// </summary>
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

        /// <summary>
        /// Creates the search panel.
        /// </summary>
        /// <returns>The search panel.</returns>
        private Panel CreateSearchPanel()
        {
            return new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(248, 249, 250), Padding = new Padding(15) };
        }

        /// <summary>
        /// Creates the layout for search controls.
        /// </summary>
        /// <returns>The table layout panel.</returns>
        private TableLayoutPanel CreateSearchLayout()
        {
            TableLayoutPanel searchLayout = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 3, RowCount = 1, Height = 40, Padding = new Padding(5) };
            return searchLayout;
        }

        /// <summary>
        /// Adds search controls (combo, text, button) to the layout.
        /// </summary>
        /// <param name="searchLayout">The layout panel.</param>
        /// <param name="noteControl">The notes display control.</param>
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

        /// <summary>
        /// Performs the note search and displays results in NotesDisplayControl.
        /// </summary>
        /// <param name="query">Search query.</param>
        /// <param name="searchType">Type of search.</param>
        /// <param name="noteControl">The notes display control.</param>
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

        /// <summary>
        /// Gets filtered notes based on search type and query.
        /// </summary>
        /// <param name="query">Search query.</param>
        /// <param name="searchType">Type of search.</param>
        /// <returns>Filtered notes.</returns>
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

        // ====================================================================
        // Refresh Notes View
        // -------------------------------------------------------------
        // A simple helper method to trigger a refresh of the main Notes view.
        // ====================================================================
        public void RefreshNotes()
        {
            btnNotes_Click(btnNotes, EventArgs.Empty);
        }

        // ====================================================================
        // Open Note Editor
        // -------------------------------------------------------------
        // Launches the NoteEditorForm for an existing note and implements
        // logic to restore the note's original state if the user cancels
        // the edit operation without saving.
        // ====================================================================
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

        /// <summary>
        /// Configures the note editor form properties.
        /// </summary>
        /// <param name="editor">The editor form.</param>
        private void ConfigureNoteEditor(NoteEditorForm editor)
        {
            editor.StartPosition = FormStartPosition.CenterScreen;
            editor.FormBorderStyle = FormBorderStyle.Sizable;
            editor.WindowState = FormWindowState.Normal;
        }

        /// <summary>
        /// Handles the closing of the note editor, restoring original if canceled.
        /// </summary>
        /// <param name="sender">The sender object.</param>
        /// <param name="e">Closing event args.</param>
        /// <param name="note">The note.</param>
        /// <param name="originalRtf">Original RTF content.</param>
        /// <param name="originalTitle">Original title.</param>
        /// <param name="originalCategoryId">Original category ID.</param>
        private void HandleNoteEditorClosing(object sender, FormClosingEventArgs e, Note note, string originalRtf, string originalTitle, int? originalCategoryId)
        {
            if (e.CloseReason == CloseReason.UserClosing &&
                (e.CloseReason == CloseReason.UserClosing || (sender as Form)?.DialogResult == null))
            {
                RestoreNoteOriginalState(note.Id, originalRtf, originalTitle, originalCategoryId, note.ModifiedDate ?? DateTime.Now);
            }
            RefreshNotes();
        }

        /// <summary>
        /// Restores the note to its original state in the database.
        /// </summary>
        /// <param name="noteId">Note ID.</param>
        /// <param name="originalRtf">Original RTF.</param>
        /// <param name="originalTitle">Original title.</param>
        /// <param name="originalCategoryId">Original category ID.</param>
        /// <param name="modifiedDate">Modified date.</param>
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

        // ====================================================================
        // Settings Button Click Handler
        // -------------------------------------------------------------
        // Clears the main content area and dynamically constructs the
        // application settings user interface using a TableLayoutPanel.
        // ====================================================================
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

        /// <summary>
        /// Initializes the settings panel and controls.
        /// </summary>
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

        /// <summary>
        /// Creates the settings panel.
        /// </summary>
        /// <returns>The settings panel.</returns>
        private Panel CreateSettingsPanel()
        {
            return new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 249, 250), Padding = new Padding(20) };
        }

        /// <summary>
        /// Creates the layout for settings.
        /// </summary>
        /// <returns>The table layout panel.</returns>
        private TableLayoutPanel CreateSettingsLayout()
        {
            TableLayoutPanel settingsLayout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(10) };
            settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            return settingsLayout;
        }

        /// <summary>
        /// Adds all setting options to the layout.
        /// </summary>
        /// <param name="settingsLayout">The layout panel.</param>
        private void AddSettingsOptions(TableLayoutPanel settingsLayout)
        {
            AddSettingRow(settingsLayout, "Default View:", CreateViewComboBox());
            AddSettingRow(settingsLayout, "Auto-Save:", CreateCheckBox("Enable auto-save every 5 minutes"));
            AddSettingRow(settingsLayout, "Theme:", CreateThemeComboBox());
            AddSettingRow(settingsLayout, "Font Size:", CreateFontSizeComboBox());
            AddSettingRow(settingsLayout, "Language:", CreateLanguageComboBox());
        }

        /// <summary>
        /// Creates the save settings button.
        /// </summary>
        /// <returns>The save button.</returns>
        private Button CreateSaveSettingsButton(TableLayoutPanel settingsLayout)
        {
            Button btnSaveSettings = new Button { Text = "Save Settings", BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(120, 35) };
            btnSaveSettings.Location = new Point(20, settingsLayout.Bottom + 20);
            return btnSaveSettings;
        }

        // ====================================================================
        // Add Setting Row Helper
        // -------------------------------------------------------------
        // A helper method to easily add a label and a control (like a ComboBox
        // or CheckBox) as a new row in a TableLayoutPanel for settings.
        // ====================================================================
        private void AddSettingRow(TableLayoutPanel layout, string labelText, Control control)
        {
            Label lbl = new Label { Text = labelText, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 10, 0) };
            layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(lbl, 0, layout.RowCount - 1);
            layout.Controls.Add(control, 1, layout.RowCount - 1);
        }

        // ====================================================================
        // Create Default View ComboBox
        // -------------------------------------------------------------
        // Creates and populates a ComboBox for selecting the default view mode.
        // ====================================================================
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

        // ====================================================================
        // Create CheckBox
        // -------------------------------------------------------------
        // Creates a standard CheckBox control with the specified text.
        // ====================================================================
        private CheckBox CreateCheckBox(string text)
        {
            return new CheckBox { Text = text };
        }

        // ====================================================================
        // Create Theme ComboBox
        // -------------------------------------------------------------
        // Creates and populates a ComboBox for selecting the application theme.
        // ====================================================================
        private ComboBox CreateThemeComboBox()
        {
            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "Light", "Dark", "System" });
            cb.SelectedIndex = 0;
            return cb;
        }

        // ====================================================================
        // Create Font Size ComboBox
        // -------------------------------------------------------------
        // Creates and populates a ComboBox for selecting the default font size.
        // ====================================================================
        private ComboBox CreateFontSizeComboBox()
        {
            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "Small", "Medium", "Large" });
            cb.SelectedIndex = 1;
            return cb;
        }

        // ====================================================================
        // Create Language ComboBox
        // -------------------------------------------------------------
        // Creates and populates a ComboBox for selecting the UI language.
        // ====================================================================
        private ComboBox CreateLanguageComboBox()
        {
            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "English", "Arabic" });
            cb.SelectedIndex = 0;
            return cb;
        }

        // ====================================================================
        // Logout Button Click Handler
        // -------------------------------------------------------------
        // Prompts the user for confirmation and, if confirmed, closes the
        // current main form and initiates an application restart
        // (to return to a login/startup screen).
        // ====================================================================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (ConfirmLogout())
            {
                this.Close();
                Application.Restart();
            }
        }

        /// <summary>
        /// Confirms logout with the user.
        /// </summary>
        /// <returns>True if confirmed.</returns>
        private bool ConfirmLogout()
        {
            return MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>
        /// يمسح لوحة المحتوى الرئيسية ويعرض الملاحظات الخاصة بالفئة المحددة (Category) داخل عنصر تحكم NotesDisplayControl.
        /// </summary>
        private void ShowCategoryNotes(Category category)
        {
            try
            {
                mainContentPanel.Controls.Clear();
                NotesDisplayControl noteControl = new NotesDisplayControl();
                mainContentPanel.Controls.Add(noteControl);
                noteControl.Dock = DockStyle.Fill;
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

        /// <summary>
        /// Gets notes for a specific category.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <returns>List of notes.</returns>
        private List<Note> GetNotesForCategory(Category category)
        {
            return context.Notes
                .Where(n => n.CategoryId == category.Id && n.UserId == CurrentUser.Id)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        /// <summary>
        /// Adds a header label for the category.
        /// </summary>
        /// <param name="categoryName">Category name.</param>
        private void AddCategoryHeader(string categoryName)
        {
            Label lblHeader = new Label { Text = $"Notes in category: {categoryName}", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(70, 130, 180), Dock = DockStyle.Top, Height = 40, TextAlign = ContentAlignment.MiddleCenter };
            mainContentPanel.Controls.Add(lblHeader);
        }

        /// <summary>
        /// Adds a back button to return to categories.
        /// </summary>
        private void AddBackToCategoriesButton()
        {
            Button btnBack = new Button { Text = "← Back to Categories", Font = new Font("Segoe UI", 9f), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, Size = new Size(150, 30), Location = new Point(10, 5) };
            btnBack.Click += (s, e) => btnCategories_Click(this, EventArgs.Empty);
            mainContentPanel.Controls.Add(btnBack);
        }

        /// <summary>
        /// Displays notes in the category.
        /// </summary>
        /// <param name="noteControl">The notes control.</param>
        /// <param name="noteItems">List of note items.</param>
        private void DisplayCategoryNotes(NotesDisplayControl noteControl, List<NotesDisplayControl.NoteItem> noteItems)
        {
            noteControl.SetNotes(noteItems);
            noteControl.RefreshDisplay(GetCurrentViewMode(), GetCurrentLayout());
        }

        /// <summary>
        /// Adds a label if the category has no notes.
        /// </summary>
        /// <param name="noteItems">List of note items.</param>
        private void AddEmptyCategoryLabelIfNeeded(List<NotesDisplayControl.NoteItem> noteItems)
        {
            if (!noteItems.Any())
            {
                Label lblEmpty = new Label { Text = "No notes in this category", Font = new Font("Segoe UI", 10f), ForeColor = Color.Gray, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
                mainContentPanel.Controls.Add(lblEmpty);
            }
        }

        /// <summary>
        /// معالج النقر (Click handler) لعنصر في القائمة، يقوم بفتح نافذة محرر ملاحظات جديدة.
        /// </summary>
        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            NoteEditorForm note = new NoteEditorForm(CurrentUser.Id);
            note.FormClosing += (s, ev) =>
            {
                if (note.DialogResult == DialogResult.OK)
                {
                    var newNote = context.Notes
                        .Where(n => n.UserId == CurrentUser.Id)
                        .OrderByDescending(n => n.CreatedDate)
                        .FirstOrDefault();
                    if (newNote != null)
                    {
                        noteControl.AddNote(newNote.Id, newNote.Title, newNote.Category?.Name ?? "Uncategorized", newNote.ContentRtf, newNote.CreatedDate);
                        noteControl.RefreshDisplay(GetCurrentViewMode(), GetCurrentLayout());
                        Notifications.Notify("New note added successfully!", this, NotificationType.Success);
                    }
                }
            };
            note.Show();
        }

        /// <summary>
        /// يقوم بتهيئة منطق الأزرار الجانبية (Sidebar) وربطها بالدوال المناسبة وتحديث حالة الزر المحدد.
        /// </summary>
        private void InitializeSidebarLogic()
        {
            btnNotes.Click += (s, e) =>
            {
                LoadNotes();
                UpdateSidebarButtonColors(btnNotes);
            };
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

        /// <summary>
        /// يقوم بتهيئة منطق القائمة العلوية (Menu Bar) وربط عناصرها بالوظائف الخاصة بها (مثل: إنشاء، حفظ، قص، عرض).
        /// </summary>
        private void InitializeMenuLogic()
        {
            fileNewNoteMenuItem.Click += HandleFileNewNote;
            fileSaveMenuItem.Click += HandleFileSave;
            editToolStripMenuItem.DropDownOpening += HandleEditMenuOpening;
            titleOnlyMenuItem.Click += HandleViewTitleOnly;
            overviewMenuItem.Click += HandleViewOverview;
            fileExportAsMenuItem.Click += HandleFileExport;
        }

        /// <summary>
        /// Handles creating a new note.
        /// </summary>
        private void HandleFileNewNote(object s, EventArgs e)
        {
            var editor = new NoteEditorForm(CurrentUser.Id);
            editor.FormClosing += (s, ev) =>
            {
                if (editor.DialogResult == DialogResult.OK)
                {
                    var newNote = context.Notes
                        .Where(n => n.UserId == CurrentUser.Id)
                        .OrderByDescending(n => n.CreatedDate)
                        .FirstOrDefault();
                    if (newNote != null)
                    {
                        noteControl.AddNote(newNote.Id, newNote.Title, newNote.Category?.Name ?? "Uncategorized", newNote.ContentRtf, newNote.CreatedDate);
                        noteControl.RefreshDisplay(GetCurrentViewMode(), GetCurrentLayout());
                        Notifications.Notify("New note added successfully!", this, NotificationType.Success);
                    }
                }
            };
            editor.Show();
        }

        /// <summary>
        /// Handles saving the current note.
        /// </summary>
        private void HandleFileSave(object s, EventArgs e)
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl?.GetSelectedNote() != null)
            {
                context.SaveChanges();
                Notifications.Notify("Note saved successfully!", this, NotificationType.Success);
            }
        }

        /// <summary>
        /// Handles the opening of the edit menu, enabling items based on selection.
        /// </summary>
        private void HandleEditMenuOpening(object s, EventArgs e)
        {
            var hasSelectedNote = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault()?.GetSelectedNote() != null;
            cutToolStripMenuItem.Enabled = hasSelectedNote;
            copyToolStripMenuItem.Enabled = hasSelectedNote;
            pasteToolStripMenuItem.Enabled = Clipboard.ContainsText();
        }

        /// <summary>
        /// معالج Title Only (مثال للاستخدام).
        /// </summary>
        private void HandleViewTitleOnly(object s, EventArgs e)
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl != null)
            {
                noteControl.RefreshDisplay(NotesDisplayControl.ViewMode.TitleOnly, GetCurrentLayout());
            }
        }

        /// <summary>
        /// معالج Overview (مثال).
        /// </summary>
        private void HandleViewOverview(object s, EventArgs e)
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl != null)
            {
                noteControl.RefreshDisplay(NotesDisplayControl.ViewMode.Overview, GetCurrentLayout());
            }
        }

        /// <summary>
        /// Handles exporting the selected note.
        /// </summary>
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

        /// <summary>
        /// يقوم بتهيئة قائمة المستخدم (User Profile) ومعالجة أحداث النقر على الصورة وتغيير الصورة وتسجيل الخروج.
        /// </summary>
        private void InitializeUserProfileLogic()
        {
            userProfilePicture.Click += (s, e) => ShowUserProfileMenu();
            myAccountMenuItem.Click += HandleMyAccountClick;
            changePhotoMenuItem.Click += HandleChangePhotoClick;
            signOutMenuItem.Click += HandleSignOutClick;
        }

        /// <summary>
        /// Handles showing the user's account information.
        /// </summary>
        private void HandleMyAccountClick(object s, EventArgs e)
        {
            var user = context.Users.Find(CurrentUser.Id);
            if (user != null)
            {
                MessageBox.Show($"Name: {user.Name}\nEmail: {user.Email}\nPhone: {user.Phone}", "Account Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Handles changing the profile photo.
        /// </summary>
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
                        if (File.Exists(ofd.FileName))
                            userProfilePicture.ImageLocation = ofd.FileName;
                        Notifications.Notify("Profile picture updated successfully!", this, NotificationType.Info);
                    }
                }
            }
        }

        /// <summary>
        /// Handles sign out.
        /// </summary>
        private void HandleSignOutClick(object s, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                Application.Restart();
            }
        }

        /// <summary>
        /// تعرض قائمة المستخدم (User Profile Menu) في الموقع الصحيح أسفل صورة المستخدم.
        /// </summary>
        private void ShowUserProfileMenu()
        {
            try
            {
                name.Text = CurrentUser.Name;
                emial.Text = CurrentUser.Email;

                userProfileMenu.Items.Clear();
                userProfileMenu.Items.Add(name);
                userProfileMenu.Items.Add(emial);
                userProfileMenu.Items.Add(new ToolStripSeparator());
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

        /// <summary>
        /// يقوم بتهيئة لوحة البحث (Search Panel) مع أدوات الإدخال والبحث وعرض النتائج.
        /// </summary>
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

        /// <summary>
        /// يقوم بتهيئة لوحة الإعدادات (Settings Panel) وعرض خيارات التخصيص المختلفة.
        /// </summary>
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

        /// <summary>
        /// ينفذ عملية البحث عن الملاحظات بناءً على النص ونوع البحث المحدد (العنوان، المحتوى، الفئة، التاريخ)
        /// ويعرض النتائج في FlowLayoutPanel.
        /// </summary>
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

        /// <summary>
        /// دالة وهمية لحفظ إعدادات المستخدم الحالية وإظهار إشعار بنجاح الحفظ.
        /// </summary>
        private void SaveSettings()
        {
            try
            {
                // Save settings logic here
                Notifications.Notify("Settings saved successfully!", this, NotificationType.Info);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error saving settings: {ex.Message}");
            }
        }

        /// <summary>
        /// Create Search Result Panel
        /// -------------------------------------------------------------
        /// Creates a dedicated UI panel (a 'card') to display a single note's
        /// summary (Title, Category, Date) within the search results list.
        /// Uses note.Id directly for edit/delete functionality.
        /// </summary>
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

            // Labels for display
            Label lblTitle = new Label { Text = note.Title, Font = new Font("Segoe UI", 11f, FontStyle.Bold), Location = new Point(10, 10), AutoSize = true };
            Label lblCategory = new Label { Text = $"Category: {note.Category?.Name ?? "Uncategorized"}", Location = new Point(10, 35), ForeColor = Color.FromArgb(70, 130, 180), AutoSize = true };
            Label lblDate = new Label { Text = note.CreatedDate.ToString("dd/MM/yyyy HH:mm"), Location = new Point(10, 55), ForeColor = Color.Gray, AutoSize = true };

            // Add labels to panel
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblCategory);
            panel.Controls.Add(lblDate);

            // Add Edit button (small button for edit)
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
            btnEdit.Click += (s, e) => OnEditNote(this, note.Id);  // Use note.Id directly
            panel.Controls.Add(btnEdit);

            // Add Delete button (small button for delete)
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
            btnDelete.Click += (s, e) => OnDeleteNote(this, note.Id);  // Use note.Id directly
            panel.Controls.Add(btnDelete);

            // Optional: Click on panel to open note for viewing/editing
            panel.Click += (s, e) => OpenNote(note);

            return panel;
        }

        /// <summary>
        /// تقوم بتهيئة شريط الأدوات (Toolbar) الرئيسي، وتعيين أيقونات ToolStripItems، وإضافة معالجات النقر (Click handlers) لكل زر.
        /// </summary>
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

        /// <summary>
        /// Configures the save button in the toolbar.
        /// </summary>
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

        /// <summary>
        /// Configures the new document button in the toolbar.
        /// </summary>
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

        /// <summary>
        /// Configures the open button in the toolbar.
        /// </summary>
        private void ConfigureOpenButton()
        {
            if (toolStripMenuItem18 != null && toolStripMenuItem18.Tag == null)
            {
                toolStripMenuItem18.Text = "📂";
                toolStripMenuItem18.ToolTipText = "Open existing document";
                toolStripMenuItem18.Click += (s, e) => LoadNotes();
                toolStripMenuItem18.Tag = true;
            }
        }

        /// <summary>
        /// Configures the export button in the toolbar.
        /// </summary>
        private void ConfigureExportButton()
        {
            if (toolStripMenuItem19 != null && toolStripMenuItem19.Tag == null)
            {
                toolStripMenuItem19.Text = "⬇";
                toolStripMenuItem19.ToolTipText = "Export document";
                toolStripMenuItem19.Click += (s, e) => ExportCurrentNote();
                toolStripMenuItem19.Tag = true;
            }
        }

        /// <summary>
        /// Configures the copy button in the toolbar.
        /// </summary>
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

        /// <summary>
        /// Configures the sort button in the toolbar.
        /// </summary>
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

        /// <summary>
        /// Configures the view type button in the toolbar.
        /// </summary>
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

        /// <summary>
        /// Configures the print button in the toolbar.
        /// </summary>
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

        /// <summary>
        /// Configures the search controls in the toolbar.
        /// </summary>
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

        /// <summary>
        /// يقوم بتصدير الملاحظة المحددة حاليًا إلى ملف (مثل RTF أو TXT)، مع دعم مُحتمل لـ PDF.
        /// </summary>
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

        /// <summary>
        /// Exports the note content to the specified file format.
        /// </summary>
        /// <param name="content">Note content.</param>
        /// <param name="fileName">File name.</param>
        /// <param name="ext">File extension.</param>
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

        /// <summary>
        /// يفتح مربع حوار الطباعة للملاحظة المحددة حاليًا. (منطق الطباعة الفعلي يحتاج إلى تنفيذ).
        /// </summary>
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
                        // TODO: Implement actual printing logic
                        Notifications.Notify("Document sent to printer", this, NotificationType.Info);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error printing note: {ex.Message}");
            }
        }

        /// <summary>
        /// يقوم بفرز الملاحظات المعروضة حاليًا داخل عنصر NotesDisplayControl حسب الحقل والاتجاه المحدد (تصاعدي/تنازلي).
        /// </summary>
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

        /// <summary>
        /// Sorts note items based on field and direction.
        /// </summary>
        /// <param name="notes">List of note items.</param>
        /// <param name="field">Sort field.</param>
        /// <param name="ascending">True for ascending.</param>
        /// <returns>Sorted enumerable of note items.</returns>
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

        private void SortByFunc(object sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            menuItem_Click(sender, e);
            if (item == null) return;

            SortByThatItems sortEnum;
            if (int.TryParse(item.Tag?.ToString(), out int sortBy))
            {
                sortEnum = (SortByThatItems)sortBy;
            }
            else if (Enum.TryParse<SortByThatItems>(item.Tag?.ToString(), true, out sortEnum))
            {
            }
            else
            {
                sortEnum = SortByThatItems.Title;
            }

            Utilities.UseSortBy.SortByThat = (int)sortEnum;
            LoadNotes(sortEnum);
        }

        private void ViewHowFunc(object sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            UseSortBy.ViewHow = int.Parse(item?.Tag?.ToString()!);
        }

        //private void toolAscenOrDescen_Click(object sender, EventArgs e)
        //{
        //    ToolStripMenuItem clickedItem = (ToolStripMenuItem)sender;

        //    bool isCurrentlyAsc = bool.Parse(clickedItem.Tag!.ToString()!);

        //    bool newIsAsc = !isCurrentlyAsc;

        //    clickedItem.Text = newIsAsc ? "🔼 Asc" : "🔽 Desc";
        //    clickedItem.Tag = newIsAsc.ToString();

        //    if (mainContentPanel == null || mainContentPanel.Controls.Count == 0) return;

        //    var controls = mainContentPanel.Controls.Cast<Control>().ToList();
        //    var sorted = newIsAsc
        //        ? controls.OrderBy(c => c.Text).ToList()
        //        : controls.OrderByDescending(c => c.Text).ToList();

        //    mainContentPanel.SuspendLayout();
        //    mainContentPanel.Controls.Clear();
        //    foreach (var ctrl in sorted)
        //        mainContentPanel.Controls.Add(ctrl);
        //    mainContentPanel.ResumeLayout();
        //}


        //private void toolAscenOrDescen_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        ToolStripMenuItem clickedItem = (ToolStripMenuItem)sender;
        //        UseSortBy.SortTybe = clickedItem; // حفظ مرجع العنصر للاستخدام لاحقاً

        //        // الحصول على NotesDisplayControl
        //        var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
        //        if (noteControl == null) return;

        //        // الحصول على القائمة الحالية من الملاحظات
        //        var currentNotes = noteControl.GetNotes();
        //        if (currentNotes == null || !currentNotes.Any()) return;

        //        // تحديد اتجاه الفرز الجديد (عكس الحالي)
        //        bool currentIsAsc = clickedItem.Tag is bool tagValue ? tagValue : true;
        //        bool newIsAsc = !currentIsAsc;

        //        // تحديث واجهة المستخدم
        //        clickedItem.Text = newIsAsc ? "🔼 Asc" : "🔽 Desc";
        //        clickedItem.Tag = newIsAsc;

        //        // تحديد حقل الفرز الحالي
        //        string sortField = DetermineSortByField();

        //        // فرز الملاحظات
        //        var sortedNotes = sortField switch
        //        {
        //            "Title" => newIsAsc
        //                ? currentNotes.OrderBy(n => n.Title).ToList()
        //                : currentNotes.OrderByDescending(n => n.Title).ToList(),
        //            "Category" => newIsAsc
        //                ? currentNotes.OrderBy(n => n.Category).ToList()
        //                : currentNotes.OrderByDescending(n => n.Category).ToList(),
        //            "Date Created" => newIsAsc
        //                ? currentNotes.OrderBy(n => n.CreatedDate).ToList()
        //                : currentNotes.OrderByDescending(n => n.CreatedDate).ToList(),
        //            "Content Size" => newIsAsc
        //                ? currentNotes.OrderBy(n => n.Content?.Length ?? 0).ToList()
        //                : currentNotes.OrderByDescending(n => n.Content?.Length ?? 0).ToList(),
        //            _ => newIsAsc
        //                ? currentNotes.OrderBy(n => n.CreatedDate).ToList()
        //                : currentNotes.OrderByDescending(n => n.CreatedDate).ToList()
        //        };

        //        // تحديث العرض
        //        noteControl.SetNotes(sortedNotes);
        //        noteControl.RefreshDisplay(noteControl.CurrentViewMode);

        //        // تحديث شريط المعلومات
        //        UpdateSortInfoBar();

        //        // إظهار إشعار للمستخدم
        //        Notifications.Notify($"Notes sorted {(newIsAsc ? "ascending" : "descending")} by {sortField}", this);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Error toggling sort order: {ex.Message}",
        //            "Sort Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        //

        private void toolAscenOrDescen_Click(object sender, EventArgs e)
        {
            try
            {
                // تأكد إن الـ sender هو نفسه العنصر
                if (!(sender is ToolStripMenuItem clickedItem)) return;

                // 1. حفظ العنصر للاستخدام لاحقاً (لو عايز)
                UseSortBy.SortTybe = clickedItem;

                // 2. جلب الـ NotesDisplayControl
                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                if (noteControl == null) return;

                var currentNotes = noteControl.GetNotes();
                if (currentNotes == null || !currentNotes.Any()) return;

                // 3. قراءة الحالة الحالية من Tag (افتراضي: true = Ascending)
                bool currentIsAsc = clickedItem.Tag is bool b ? b : true;
                bool newIsAsc = !currentIsAsc;

                // 4. تحديث الـ Tag والنص (مع اسم الحقل)
                clickedItem.Tag = newIsAsc;
                string sortField = DetermineSortByField();
                clickedItem.Text = $"{(newIsAsc ? "Asc" : "Desc")} {sortField}";

                // 5. فرز الملاحظات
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

                // 6. تحديث العرض
                noteControl.SetNotes(sortedNotes);
                noteControl.RefreshDisplay(noteControl.CurrentViewMode);

                // 7. تحديث شريط الحالة + إشعار
                UpdateSortInfoBar();
                Notifications.Notify($"Sorted {(newIsAsc ? "ascending" : "descending")} by {sortField}", this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sort error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// معالج النقر على toolStripMenuItem24 (تبديل ViewType).
        /// </summary>
        private void toolStripMenuItem24_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            ViewTypeFunc(sender, e);  // استخدم الدالة المعدّلة
            item.Tag = item.Tag?.ToString() == "List" ? "Grid" : "List";  // تبديل Tag
        }

        /// <summary>
        /// معالج النقر على toolStripMenuItem25 (تبديل ViewType).
        /// </summary>
        private void toolStripMenuItem25_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item == null) return;
            int currentValue = (int)Utilities.UseSortBy.ViewType; // الحصول على القيمة الحالية كـ int
            int num = currentValue == 0 ? 1 : 0; // تبديل بين 0 (List) و 1 (Grid)
            Utilities.UseSortBy.ViewType = (ViewTypeItems)num; // تعيين الجديد مع cast صريح
            item.Tag = num.ToString(); // احفظ Tag كـ string
            ViewTypeFunc(sender, e); // حدّث
        }
        /// <summary>
        /// يحدّث نوع العرض (ViewType) بناءً على العنصر المحدد، باستخدام int للـ ViewType.
        /// </summary>
        private void ViewTypeFunc(object sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            if (item == null || item.Tag == null)
            {
                Utilities.UseSortBy.ViewType = (ViewTypeItems)0; // افتراضي: List (0) مع cast صريح
                return;
            }
            string tagValue = item.Tag.ToString().ToLower(); // حوّل Tag لـ string
                                                             // حدّث ViewType كـ int بناءً على Tag
            int newViewType;
            if (tagValue.Contains("list") || tagValue == "0")
            {
                newViewType = 0; // List
            }
            else if (tagValue.Contains("grid") || tagValue == "1")
            {
                newViewType = 1; // Grid
            }
            else
            {
                newViewType = 0; // افتراضي: List
                System.Diagnostics.Debug.WriteLine($"Invalid ViewType Tag: {tagValue}. Using 0 (List).");
            }
            Utilities.UseSortBy.ViewType = (ViewTypeItems)newViewType; // تعيين مع cast صريح للـ enum
                                                                       // حدّث العرض
            UpdateCurrentDisplay();
        }
        /// <summary>
        /// تحدّث العرض الحالي باستخدام ViewMode و DisplayLayout.
        /// </summary>
        private void UpdateCurrentDisplay()
        {
            var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
            if (noteControl != null)
            {
                var viewMode = GetCurrentViewMode();  // ViewMode enum
                var layout = GetCurrentLayout();  // DisplayLayout enum
                noteControl.RefreshDisplay(viewMode, layout);
            }
        }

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

        private void toolBtnViewsMode_Click(object sender, EventArgs e)
        {
            // View modes in order: Overview (default), Complex, Full, TitleOnly, loop back
            var viewModes = new List<ToolStripMenuItem> { overviewMenuItem, complexMenuItem, fullMenuItem, titleOnlyMenuItem };
            var checkedIndex = viewModes.FindIndex(m => m.Checked);
            var nextIndex = (checkedIndex + 1) % viewModes.Count;

            // Uncheck all and check the next one
            foreach (var mode in viewModes) mode.Checked = false;
            viewModes[nextIndex].Checked = true;

            // Sync with toolbar if needed (assuming toolStripMenuItem30 is the menu)
            var toolbarModes = new List<ToolStripMenuItem> { toolStripMenuItem32, toolStripMenuItem33, toolStripMenuItem34, toolStripMenuItem31 };
            foreach (var mode in toolbarModes) mode.Checked = false;
            toolbarModes[nextIndex].Checked = true;

            // Refresh display
            UpdateCurrentDisplay();
        }

        private void toolSortBy_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem == null) return;

            // Sync check with main menu sort items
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

            // Execute the sort code
            SortByFunc(sender, e);
        }

        private void toolSortByMainStrip_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem == null) return;

            // Sync check with toolbar sort items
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

            // Execute the sort code
            SortByFunc(sender, e);
        }

    }
}