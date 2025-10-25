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
using User = Digital_Notes_Manager.Models.User;

namespace Digital_Notes_Manager
{
    public partial class MainForm_Dashboard : Form
    {
        // -------------------------------------------------------------
        // Private fields used for data context and user management.
        // -------------------------------------------------------------
        private DigitalNotesManagerSystemDBContext context;
        private readonly User CurrentUser;
        private ToolStripMenuItem name;
        private ToolStripMenuItem emial;

        // ---------------------------------------------------------------------------
        //  Publibc Probety For All Sord Or Search By Controller FOr UseSortBy Class
        // ---------------------------------------------------------------------------





        // =============================================================
        // Constructor: MainForm_Dashboard(User user, string message)
        // -------------------------------------------------------------
        // Initializes the main dashboard with a user instance and
        // displays a welcome notification message.
        // =============================================================
        public MainForm_Dashboard(Models.User user, string message) : this()
        {
            try
            {
                // Display a welcome notification for the user
                Notifications.Notfy(message + user.Name, this);

                // Store the current user reference
                CurrentUser = user;

                // Initialize dashboard logic and UI sections
                InitializeMenuLogic();
                InitializeSidebarLogic();
                InitializeUserProfileLogic();

                // Load user notes when the form starts
                LoadNotes();
            }
            catch (Exception ex)
            {
                // Error handling for initialization
                MessageBox.Show($"Error initializing dashboard: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //btnSidebarToggle.Click += ToggleSidebar;
        }

        // =============================================================
        // Method: LoadNotes()
        // -------------------------------------------------------------
        // Loads all notes related to the logged-in user.
        // Retrieves notes with their categories and displays them
        // inside the main content panel.
        // =============================================================
        private void LoadNotes(SortByThatItems? sortType = null)
        {
            try
            {
                mainContentPanel.Controls.Clear();
                mainContentPanel.Controls.Add(noteControl);
                noteControl.Dock = DockStyle.Fill;
                noteControl.Padding = new Padding(10, 50, 10, 0);

                // 🔹 نحاول نجيب البيانات من SortBy أولاً
                var sortedNotes = UseSortBy.SortBy(context, sortType);

                List<Note> notes;

                if (sortedNotes == null || sortedNotes.Count == 0)
                {
                    // 🔹 fallback لو مفيش sorting
                    notes = context.Notes
                        .Include(n => n.Category)
                        .Where(n => n.UserId == CurrentUser.Id)
                        .OrderByDescending(n => n.CreatedDate)
                        .ToList();
                }
                else
                {
                    // 🔹 استخدم النتائج اللي رجعت من SortBy
                    notes = sortedNotes.Where(n => n.UserId == CurrentUser.Id).ToList();
                }

                // 🔹 تحويل النوتس لعناصر عرض
                var noteItems = notes.Select(n => new NotesDisplayControl.NoteItem
                {
                    Title = n.Title,
                    Category = n.Category?.Name ?? "Uncategorized",
                    Content = n.ContentRtf,
                    CreatedDate = n.CreatedDate
                }).ToList();

                // 🔹 عرض النوتس
                noteControl.SetNotes(noteItems);
                noteControl.RefreshDisplay(NotesDisplayControl.ViewMode.Overview);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading notes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============================================================
        // Default Constructor: MainForm_Dashboard()
        // -------------------------------------------------------------
        // Initializes the form, database context, event handlers, and
        // loads a placeholder note display.
        // =============================================================
        NotesDisplayControl noteControl;
        public MainForm_Dashboard()
        {
            InitializeComponent();
            InitializeEventHandlers();
            Utilities.UseSortBy.mainContentPanel = mainContentPanel;
            context = new DigitalNotesManagerSystemDBContext();



            // Prepare and add the default notes display control
            noteControl = new NotesDisplayControl();
            mainContentPanel.Controls.Clear();
            mainContentPanel.Controls.Add(noteControl);
            noteControl.Dock = DockStyle.Fill;

            //  Timer FOr SidebarPanel
            TimerToggleSidebar.Interval = 15; // 15ms per tick for smooth animation
            TimerToggleSidebar.Tick += TimerToggleSidebar_Tick;
        }

        // =============================================================
        // Method: InitializeEventHandlers()
        // -------------------------------------------------------------
        // Binds all menu and toolbar click events to their appropriate
        // handlers for sorting, viewing, and profile interaction.
        // =============================================================
        private void InitializeEventHandlers()
        {
            // ---------------------------------------------------------
            // Profile Panel: Opens user profile menu when clicked
            // ---------------------------------------------------------
            userProfilePanel.Click += (s, e) =>
            {
                var menuLocation = userProfilePanel.PointToScreen(new Point(0, userProfilePanel.Height));
                userProfileMenu.Show(menuLocation);
            };

            // ---------------------------------------------------------
            // Sort Order Toggle Handlers
            // ---------------------------------------------------------
            foreach (var item in new[] { toolSortOrderMenuItem, toolAscenOrDescen })
                item.Click += SortOrderToggle_Click;

            // ---------------------------------------------------------
            // View Mode Handlers (Title Only, Overview, Complex, Full)
            // ---------------------------------------------------------
            AddClickHandlers(ViewMode_Click,
                titleOnlyMenuItem, overviewMenuItem, complexMenuItem, fullMenuItem,
                toolStripMenuItem31, toolStripMenuItem32, toolStripMenuItem33, toolStripMenuItem34,
                toolTitleOnlyMenuItem, toolOverviewMenuItem, toolComplexMenuItem, toolFullMenuItem,
                toolStripMenuItem24, toolStripMenuItem25, toolStripMenuItem26, toolStripMenuItem27);

            // ---------------------------------------------------------
            // View Type Handlers (List or Grid)
            // ---------------------------------------------------------
            AddClickHandlers(ViewType_Click,
                listViewMenuItem, gridViewMenuItem,
                toolStripMenuItem14, toolStripMenuItem15,
                toolListViewMenuItem, toolGridViewMenuItem,
                toolStripMenuItem20, toolStripMenuItem21);

            // ---------------------------------------------------------
            // Sort Order Handlers (Ascending/Descending)
            // ---------------------------------------------------------
            AddClickHandlers(SortOrder_Click,
                titleAscMenuItem, titleDescMenuItem, categoryAscMenuItem, categoryDescMenuItem,
                dateAscMenuItem, dateDescMenuItem, sizeAscMenuItem, sizeDescMenuItem,
               toolAscenOrDescen);

            // ---------------------------------------------------------
            // Sort By Parent Menu (Title, Category, Date, Size)
            // ---------------------------------------------------------
            //AddClickHandlers(SortByParent_Click,
            //    sortByTitleMenuItem, sortByCategoryMenuItem, sortByDateMenuItem, sortBySizeMenuItem,
            //    toolSortByName, toolSortByCategory, toolSortByDate, toolSortByContent);

            // ---------------------------------------------------------
            // Sort By Tool Menu
            // ---------------------------------------------------------
            //AddClickHandlers(toolSortByToolMenu_Click,
            //    toolSortByName, toolSortByCategory, toolSortByDate, toolSortByContent);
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
                // Show the name of the clicked item for debugging or feedback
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

            bool isAsc = item.Tag?.ToString() != "Ascending";
            string symbol = isAsc ? "🔼 Asce" : "🔽 Desc";
            string tag = isAsc ? "Ascending" : "Descending";

            // Update both related menu items simultaneously
            foreach (var i in new[] { toolSortOrderMenuItem, toolAscenOrDescen })
            {
                i.Text = symbol;
                i.Tag = tag;
                i.ToolTipText = $"Currently: {tag} - Click to toggle";
            }

            UpdateSortInfoBar();
        }

        // ====================================================================
        // 3. View Mode Switching
        // --------------------------------------------------------------------
        // Handles user selection of viewing modes such as Title Only,
        // Overview, Complex, or Full, ensuring synchronization between
        // duplicate menus.
        // ====================================================================
        private void ViewMode_Click(object sender, EventArgs e)
        {
            var clicked = sender as ToolStripMenuItem;
            if (clicked == null) return;

            var allModes = new[]
            {
            titleOnlyMenuItem, overviewMenuItem, complexMenuItem, fullMenuItem,
            toolStripMenuItem31, toolStripMenuItem32, toolStripMenuItem33, toolStripMenuItem34
        };

            // Uncheck all first, then check only the selected ones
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
        private void ViewType_Click(object sender, EventArgs e)
        {
            var clicked = sender as ToolStripMenuItem;
            if (clicked == null) return;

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
                foreach (ToolStripMenuItem i in parent.DropDownItems)
                    i.Checked = false;

                clicked.Checked = true;
                UpdateSortInfoBar();
            }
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
            string sortBy = "Unknown", sortOrder = toolSortOrderMenuItem.Tag?.ToString() ?? "Ascending";

            if (titleAscMenuItem.Checked || titleDescMenuItem.Checked)
                sortBy = "Title";
            else if (categoryAscMenuItem.Checked || categoryDescMenuItem.Checked)
                sortBy = "Category";
            else if (dateAscMenuItem.Checked || dateDescMenuItem.Checked)
                sortBy = "Date Created";
            else if (sizeAscMenuItem.Checked || sizeDescMenuItem.Checked)
                sortBy = "Content Size";

            lblSortInfo.Text = $"Sorted by: {sortBy} ({sortOrder})";
        }

        // ==========================================================================
        // Timer for smooth sidebar toggle animation
        // ==========================================================================
        //private Timer TimerToggleSidebar;
        private int SidebarTargetWidth;
        private const int SidebarCollapsedWidth = 80;
        private const int SidebarExpandedWidth = 180;
        private const int SidebarStep = 10; // pixels per tick


        // ==========================================================================
        // Event: Sidebar Toggle Button Click
        // ==========================================================================
        //private void ToggleSidebar(object sender, EventArgs e)
        //{
        //    // تحديد العرض المستهدف
        //    SidebarTargetWidth = sidebarPanel.Width > SidebarCollapsedWidth ? SidebarCollapsedWidth : SidebarExpandedWidth;

        //    // بدء الـ Timer لتحريك sidebar
        //    TimerToggleSidebar.Start();
        //}

        // ==========================================================================
        // Event: Sidebar Toggle Button Click
        // ==========================================================================
        // Determines target width and starts sidebar animation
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
            int smoothStep = 10; // Smaller = smoother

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
                TimerToggleSidebar.Stop(); // Stop timer at target width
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
                if (ctrl is Button btn && btn != btnSidebarToggle) // Exclude toggle button
                {
                    btn.Width = sidebarPanel.Width; // Keep full width
                    btn.TextAlign = isCollapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                    btn.Text = GetOriginalButtonText(btn.Name); // Restore original text
                }
            }

            // Keep toggle button in its original place, unchanged
            // panelBtnToggle.Left = (sidebarPanel.Width - panelBtnToggle.Width) / 2; // Not needed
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

            // Make profile picture circular
            if (userProfilePicture.Width > 0 && userProfilePicture.Height > 0)
            {
                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddEllipse(0, 0, userProfilePicture.Width - 1, userProfilePicture.Height - 1);
                userProfilePicture.Region = new Region(gp);
            }

            // Initialize user profile dropdown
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

            btnNotes.BackColor = Color.FromArgb(70, 130, 180);
            btnCategories.BackColor = Color.FromArgb(55, 55, 60);
            btnSearch.BackColor = Color.FromArgb(55, 55, 60);
            btnSettings.BackColor = Color.FromArgb(55, 55, 60);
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

                // Add button first, then flow panel below
                categoriesPanel.Controls.Add(flowLayout);
                categoriesPanel.Controls.Add(btnAddCategory);

                mainContentPanel.Controls.Add(categoriesPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================================
        // CreateCategoriesBasePanel: Builds the base panel and header for categories
        // ====================================================================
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

        // ====================================================================
        // CreateAddCategoryButton: Creates the "Add New Category" button
        // ====================================================================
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

        // ====================================================================
        // CreateCategoriesFlowPanel: Builds the scrollable panel for category cards
        // ====================================================================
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

        // ====================================================================
        // AddCategoriesCards: Queries categories and adds them as cards to the flow panel
        // ====================================================================
        private void AddCategoriesCards(FlowLayoutPanel flowLayout)
        {
            var categories = context.Categories
                .Include(c => c.Notes)
                .Select(c => new
                {
                    Category = c,
                    NoteCount = c.Notes.Count(n => n.UserId == CurrentUser.Id)
                })
                .OrderByDescending(x => x.NoteCount)
                .ToList();

            foreach (var categoryData in categories)
            {
                Panel categoryCard = CreateCategoryCard(categoryData.Category, categoryData.NoteCount);
                flowLayout.Controls.Add(categoryCard);
            }
        }

        // ====================================================================
        // Categories Button Click Handler
        // -------------------------------------------------------------
        // Loads and displays all categories, then updates the UI to show 
        // the Categories button as the currently selected tab.
        // ====================================================================
        private void btnCategories_Click(object sender, EventArgs e)
        {
            LoadCategories(); // Call a method to populate the UI with category cards

            // Update selected button appearance
            btnCategories.BackColor = Color.FromArgb(70, 130, 180); // Set active/selected color
            btnNotes.BackColor = Color.FromArgb(55, 55, 60);       // Set inactive color
            btnSearch.BackColor = Color.FromArgb(55, 55, 60);      // Set inactive color
            btnSettings.BackColor = Color.FromArgb(55, 55, 60);    // Set inactive color
        }

        // ====================================================================
        // Create Category Card
        // -------------------------------------------------------------
        // Constructs a custom Panel control (a 'card') to display category 
        // information, note count, and interaction buttons (Edit/Delete).
        // ====================================================================
        private Panel CreateCategoryCard(Category category, int noteCount)
        {
            Panel card = new Panel(); // Create the main container panel
            card.Size = new Size(200, 120);
            card.BackColor = Color.White;
            card.Margin = new Padding(10, 50, 10, 0);
            //card.Top = 50;
            card.Padding = new Padding(10);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Cursor = Cursors.Hand; // Provide visual feedback that the card is clickable

            // Add hover effect using lambda expressions for event handlers
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(245, 245, 245); // Light gray on hover
            };
            card.MouseLeave += (s, e) =>
            {
                card.BackColor = Color.White; // Restore original color
            };

            Label lblName = new Label();
            lblName.Text = category.Name;
            lblName.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            lblName.Dock = DockStyle.Top; // Position label at the top
            lblName.Height = 30;
            lblName.TextAlign = ContentAlignment.MiddleCenter;

            Label lblCount = new Label();
            lblCount.Text = $"Notes Count: {noteCount}";
            lblCount.Font = new Font("Segoe UI", 10f);
            lblCount.ForeColor = Color.FromArgb(70, 130, 180);
            lblCount.Dock = DockStyle.Top;
            lblCount.Height = 25;
            lblCount.TextAlign = ContentAlignment.MiddleCenter;

            Panel buttonsPanel = new Panel(); // Panel to hold the action buttons
            buttonsPanel.Dock = DockStyle.Bottom;
            buttonsPanel.Height = 35;

            // Edit button
            Button btnEdit = new Button();
            btnEdit.Text = "✎ Edit";
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Size = new Size(70, 30);
            btnEdit.Location = new Point(10, 2);
            btnEdit.BackColor = Color.FromArgb(70, 130, 180);
            btnEdit.ForeColor = Color.White;
            btnEdit.Click += (s, e) => EditCategory(category); // Attach handler to call EditCategory with the specific object

            // Delete button
            Button btnDelete = new Button();
            btnDelete.Text = "🗑 Delete";
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Size = new Size(70, 30);
            btnDelete.Location = new Point(90, 2);
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.ForeColor = Color.White;
            btnDelete.Click += (s, e) => DeleteCategory(category); // Attach handler to call DeleteCategory with the specific object

            buttonsPanel.Controls.AddRange(new Control[] { btnEdit, btnDelete }); // Add buttons to the button panel

            card.Controls.Add(buttonsPanel); // Controls are added in reverse Z-order (bottom to top)
            card.Controls.Add(lblCount);
            card.Controls.Add(lblName);

            // Add click handler to show notes in this category
            card.Click += (s, e) => ShowCategoryNotes(category); // Click event for the entire card

            return card;
        }

        // ====================================================================
        // Add Category Button Click Handler
        // -------------------------------------------------------------
        // Opens a modal input dialog to get the name for a new category, 
        // saves the new category to the database, and refreshes the view.
        // ====================================================================
        private void BtnAddCategory_Click(object sender, EventArgs e)
        {
            using (var inputBox = new Form()) // Use 'using' for automatic disposal of the Form
            {
                inputBox.Text = "Add New Category";
                inputBox.Size = new Size(300, 150);
                inputBox.StartPosition = FormStartPosition.CenterParent; // Center the dialog over the main form
                inputBox.FormBorderStyle = FormBorderStyle.FixedDialog; // Prevent resizing
                inputBox.MaximizeBox = false;
                inputBox.MinimizeBox = false;

                TextBox txtName = new TextBox();
                txtName.Size = new Size(200, 25);
                txtName.Location = new Point(50, 20);

                Button btnOk = new Button();
                btnOk.Text = "OK";
                btnOk.DialogResult = DialogResult.OK;
                btnOk.Location = new Point(50, 60);

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Location = new Point(150, 60);

                inputBox.Controls.AddRange(new Control[] { txtName, btnOk, btnCancel });
                inputBox.AcceptButton = btnOk;   // Allows 'Enter' key to press OK
                inputBox.CancelButton = btnCancel; // Allows 'Esc' key to press Cancel

                // Check if the dialog was closed with 'OK' and the text box is not empty
                if (inputBox.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txtName.Text))
                {
                    var category = new Category { Name = txtName.Text };
                    context.Categories.Add(category); // Add the new entity to the data context
                    context.SaveChanges(); // Commit changes to the database
                    btnCategories_Click(this, EventArgs.Empty); // Refresh view to show the new category
                }
            }
        }

        // ====================================================================
        // Edit Category Dialog Handler
        // -------------------------------------------------------------
        // Opens a modal dialog pre-filled with the current category name, 
        // updates the name in the database upon confirmation, and refreshes the view.
        // ====================================================================
        private void EditCategory(Category category)
        {
            using (var inputBox = new Form()) // Use 'using' for automatic disposal of the Form
            {
                inputBox.Text = "Edit Category";
                inputBox.Size = new Size(300, 150);
                inputBox.StartPosition = FormStartPosition.CenterParent;
                inputBox.FormBorderStyle = FormBorderStyle.FixedDialog;

                TextBox txtName = new TextBox();
                txtName.Text = category.Name; // Pre-fill textbox with the current category name
                txtName.Size = new Size(200, 25);
                txtName.Location = new Point(50, 20);

                Button btnOk = new Button();
                btnOk.Text = "OK";
                btnOk.DialogResult = DialogResult.OK;
                btnOk.Location = new Point(50, 60);

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Location = new Point(150, 60);

                inputBox.Controls.AddRange(new Control[] { txtName, btnOk, btnCancel });

                // Check if the dialog was closed with 'OK' and the text box is not empty
                if (inputBox.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txtName.Text))
                {
                    category.Name = txtName.Text; // Update the category object's name
                    context.SaveChanges(); // Persist the updated name to the database
                    btnCategories_Click(this, EventArgs.Empty); // Refresh view to show the updated name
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
            // Show a confirmation dialog to prevent accidental deletion
            if (MessageBox.Show("Are you sure you want to delete this category?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (hasNotes(category))
                {
                    context.Categories.Remove(category); // Mark the entity for deletion
                    context.SaveChanges(); // Execute the deletion in the database
                    btnCategories_Click(this, EventArgs.Empty); // Refresh view after deletion
                }
                else
                    Notifications.Notfy("Can't Remove this Category , Coz it's Content about Some note", this);
            }
        }


        // ==========================================================================
        // Method: hasNotes
        // Purpose: Checks if a given category contains any notes.
        // Parameters:
        //   - category: The Category object to check for associated notes.
        // Returns:
        //   - bool: true if there are notes associated with the category, false otherwise.
        // Usage:
        //   This method is used before deleting a category to prevent removing a category
        //   that still has notes associated with it.
        // ==========================================================================
        private bool hasNotes(Category category)
        {
            // Use LINQ Any() to determine if any notes exist with the given CategoryId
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
                // Clear current content from the main display area
                mainContentPanel.Controls.Clear();

                // Create search panel
                Panel searchPanel = new Panel();
                searchPanel.Dock = DockStyle.Fill;
                searchPanel.BackColor = Color.FromArgb(248, 249, 250);
                searchPanel.Padding = new Padding(15);

                // Create search controls
                TableLayoutPanel searchLayout = new TableLayoutPanel(); // Use TableLayoutPanel for structured layout
                searchLayout.Dock = DockStyle.Top;
                searchLayout.ColumnCount = 3;
                searchLayout.RowCount = 1;
                searchLayout.Height = 40;
                searchLayout.Padding = new Padding(5);

                ComboBox cbSearchType = new ComboBox(); // Dropdown for selecting search criteria
                cbSearchType.Items.AddRange(new string[] {
                    "Title",
                    "Content",
                    "Category",
                    "Date"
                });
                cbSearchType.SelectedIndex = 0;
                cbSearchType.Width = 150;

                TextBox txtSearchQuery = new TextBox();
                txtSearchQuery.PlaceholderText = "Enter search term...";
                txtSearchQuery.Width = 300;

                Button btnDoSearch = new Button();
                btnDoSearch.Text = "Search";
                btnDoSearch.BackColor = Color.FromArgb(70, 130, 180);
                btnDoSearch.ForeColor = Color.White;
                btnDoSearch.FlatStyle = FlatStyle.Flat;
                btnDoSearch.Width = 100;

                // Create results panel
                FlowLayoutPanel resultsPanel = new FlowLayoutPanel(); // Panel to display search results vertically
                resultsPanel.Dock = DockStyle.Fill;
                resultsPanel.AutoScroll = true; // Enable scrolling if content exceeds panel size
                resultsPanel.FlowDirection = FlowDirection.TopDown;
                resultsPanel.WrapContents = false;

                // Add search handler using a lambda expression for the Click event
                btnDoSearch.Click += (s, ev) =>
                {
                    resultsPanel.Controls.Clear();
                    string searchType = cbSearchType.SelectedItem.ToString();
                    string query = txtSearchQuery.Text.Trim();

                    if (string.IsNullOrEmpty(query)) return;

                    var notes = context.Notes
                        .Include(n => n.Category) // Eagerly load the Category for display/filtering
                        .Where(n => n.UserId == CurrentUser.Id); // Filter notes by the current logged-in user

                    // Apply search filter based on available properties
                    switch (searchType)
                    {
                        case "Title":
                            notes = notes.Where(n => n.Title.Contains(query)); // LINQ query for title containment
                            break;
                        case "Content":
                            notes = notes.Where(n => n.ContentRtf.Contains(query)); // Search in Rich Text Format content
                            break;
                        case "Category":
                            notes = notes.Where(n => n.Category.Name.Contains(query)); // Search by category name
                            break;
                        case "Date":
                            if (DateTime.TryParse(query, out DateTime searchDate)) // Attempt to parse the query as a date
                            {
                                // Compare only the date component, ignoring the time part for day-level search
                                notes = notes.Where(n => n.CreatedDate.Date == searchDate.Date);
                            }
                            break;
                    }

                    var results = notes.ToList(); // Execute the LINQ query against the database

                    // Display results
                    if (results.Any()) // Check if any notes were found
                    {
                        foreach (var note in results)
                        {
                            var notePanel = CreateSearchResultPanel(note);
                            resultsPanel.Controls.Add(notePanel);
                        }
                    }
                    else
                    {
                        Label lblNoResults = new Label();
                        lblNoResults.Text = "No results found";
                        lblNoResults.AutoSize = true;
                        lblNoResults.Font = new Font("Segoe UI", 10F);
                        lblNoResults.ForeColor = Color.Gray;
                        resultsPanel.Controls.Add(lblNoResults);
                    }

                    // Add result count
                    Label lblResults = new Label();
                    lblResults.Text = $"Found {results.Count} results";
                    lblResults.Dock = DockStyle.Top;
                    lblResults.Padding = new Padding(0, 10, 0, 10);
                    resultsPanel.Controls.Add(lblResults);
                };

                // Add controls to layout
                searchLayout.Controls.Add(cbSearchType, 0, 0);
                searchLayout.Controls.Add(txtSearchQuery, 1, 0);
                searchLayout.Controls.Add(btnDoSearch, 2, 0);

                // Add layouts to panel
                // Add resultsPanel first so it appears below searchLayout (which is DockStyle.Top)
                searchPanel.Controls.Add(resultsPanel);
                searchPanel.Controls.Add(searchLayout);

                // Add to main panel
                mainContentPanel.Controls.Add(searchPanel);

                // Update selected button appearance
                btnSearch.BackColor = Color.FromArgb(70, 130, 180);
                btnNotes.BackColor = Color.FromArgb(55, 55, 60);
                btnCategories.BackColor = Color.FromArgb(55, 55, 60);
                btnSettings.BackColor = Color.FromArgb(55, 55, 60);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in search: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================================
        // Create Search Result Panel
        // -------------------------------------------------------------
        // Creates a dedicated UI panel (card) to display a single note's 
        // summary (Title, Category, Date) within the search results list.
        // ====================================================================
        private Panel CreateSearchResultPanel(Note note)
        {
            Panel panel = new Panel();
            // Set width relative to the container panel
            panel.Size = new Size(mainContentPanel.Width - 50, 80);
            panel.BackColor = Color.White;
            panel.Padding = new Padding(10);
            panel.Margin = new Padding(0, 0, 0, 10);
            panel.BorderStyle = BorderStyle.FixedSingle;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = note.Title;
            lblTitle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblTitle.Location = new Point(10, 10);
            lblTitle.AutoSize = true;

            // Category
            Label lblCategory = new Label();
            // Use the null-conditional operator '?.' for safe access to Category Name, providing a default if null
            lblCategory.Text = $"Category: {note.Category?.Name ?? "Uncategorized"}";
            lblCategory.Location = new Point(10, 35);
            lblCategory.ForeColor = Color.FromArgb(70, 130, 180);
            lblCategory.AutoSize = true;

            // Date
            Label lblDate = new Label();
            lblDate.Text = note.CreatedDate.ToString("dd/MM/yyyy HH:mm");
            lblDate.Location = new Point(10, 55);
            lblDate.ForeColor = Color.Gray;
            lblDate.AutoSize = true;

            panel.Controls.AddRange(new Control[] { lblTitle, lblCategory, lblDate });

            // Add click handler to open note
            panel.Click += (s, e) => OpenNote(note); // Attach an event to open the full note editor
            return panel;
        }

        // ====================================================================
        // Refresh Notes View
        // -------------------------------------------------------------
        // A simple helper method to trigger a refresh of the main Notes view.
        // ====================================================================
        public void RefreshNotes()
        {
            // Simulate a click on the Notes button to reload the main note list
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
                // Store original formatting before opening the editor
                string originalRtf = note.ContentRtf;
                string originalTitle = note.Title;
                int? originalCategoryId = note.CategoryId; // Store the original CategoryId

                // Create and show note editor form with the existing note
                NoteEditorForm editor = new NoteEditorForm(note);
                editor.StartPosition = FormStartPosition.CenterScreen;
                editor.FormBorderStyle = FormBorderStyle.Sizable;
                editor.WindowState = FormWindowState.Normal;

                // Subscribe to form closing event using a lambda expression
                editor.FormClosing += (s, e) =>
                {
                    // Check if the form was closed by the user (Cancel or X) and not by an OK/Save action
                    if (e.CloseReason == CloseReason.UserClosing &&
                        ((s as Form)?.DialogResult == DialogResult.Cancel ||
                         (s as Form)?.DialogResult == null))
                    {
                        // User clicked Cancel or X button - restore original formatting
                        using (var context = new DigitalNotesManagerSystemDBContext()) // Create a new context for restoration
                        {
                            var noteToRestore = context.Notes.Find(note.Id); // Find the note entity in a fresh context
                            if (noteToRestore != null)
                            {
                                // Rollback changes to the original values
                                noteToRestore.ContentRtf = originalRtf;
                                noteToRestore.Title = originalTitle;
                                noteToRestore.CategoryId = originalCategoryId;
                                noteToRestore.ModifiedDate = note.ModifiedDate; // Keep original modified date
                                context.SaveChanges(); // Persist the rollback
                            }
                        }
                    }

                    // Refresh notes list regardless of save or cancel
                    RefreshNotes();
                };

                editor.Show(); // Display the non-modal form
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening note: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                // Clear current content
                mainContentPanel.Controls.Clear();

                // Create settings panel
                Panel settingsPanel = new Panel();
                settingsPanel.Dock = DockStyle.Fill;
                settingsPanel.BackColor = Color.FromArgb(248, 249, 250);
                settingsPanel.Padding = new Padding(20);

                // Create settings controls
                TableLayoutPanel settingsLayout = new TableLayoutPanel();
                settingsLayout.Dock = DockStyle.Top;
                settingsLayout.AutoSize = true;
                settingsLayout.ColumnCount = 2;
                // Set column widths using percentages for responsive layout
                settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
                settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
                settingsLayout.Padding = new Padding(10);

                // Add settings options by calling helper methods
                AddSettingRow(settingsLayout, "Default View:", CreateViewComboBox());
                AddSettingRow(settingsLayout, "Auto-Save:", CreateCheckBox("Enable auto-save every 5 minutes"));
                AddSettingRow(settingsLayout, "Theme:", CreateThemeComboBox());
                AddSettingRow(settingsLayout, "Font Size:", CreateFontSizeComboBox());
                AddSettingRow(settingsLayout, "Language:", CreateLanguageComboBox());

                // Add save button
                Button btnSaveSettings = new Button();
                btnSaveSettings.Text = "Save Settings";
                btnSaveSettings.BackColor = Color.FromArgb(70, 130, 180);
                btnSaveSettings.ForeColor = Color.White;
                btnSaveSettings.FlatStyle = FlatStyle.Flat;
                btnSaveSettings.Size = new Size(120, 35);
                // Position the save button below the TableLayoutPanel
                btnSaveSettings.Location = new Point(20, settingsLayout.Bottom + 20);

                // Add controls to panel
                settingsPanel.Controls.Add(btnSaveSettings);
                settingsPanel.Controls.Add(settingsLayout);

                // Add to main panel
                mainContentPanel.Controls.Add(settingsPanel);

                // Update selected button appearance
                btnSettings.BackColor = Color.FromArgb(70, 130, 180);
                btnNotes.BackColor = Color.FromArgb(55, 55, 60);
                btnCategories.BackColor = Color.FromArgb(55, 55, 60);
                btnSearch.BackColor = Color.FromArgb(55, 55, 60);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading settings: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================================
        // Add Setting Row Helper
        // -------------------------------------------------------------
        // A helper method to easily add a label and a control (like a ComboBox 
        // or CheckBox) as a new row in a TableLayoutPanel for settings.
        // ====================================================================
        private void AddSettingRow(TableLayoutPanel layout, string label, Control control)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleRight;
            lbl.Padding = new Padding(0, 0, 10, 0);

            // Increment row count and style for the new setting
            layout.RowCount = layout.RowCount + 1;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            // Add Label to column 0 and Control to column 1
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
            // Show a confirmation dialog before logging out
            if (MessageBox.Show("Are you sure you want to log out?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Close the current form and show the login form
                this.Close();
                Application.Restart(); // Advanced: Restarts the application instance to re-launch the startup form
            }
        }/// <summary>
         /// يمسح لوحة المحتوى الرئيسية ويعرض الملاحظات الخاصة بالفئة المحددة (Category) داخل عنصر تحكم NotesDisplayControl.
         /// </summary>
        private void ShowCategoryNotes(Category category)
        {
            try
            {
                // Clear current content
                mainContentPanel.Controls.Clear();

                // Create new NotesDisplayControl
                NotesDisplayControl noteControl = new NotesDisplayControl();
                mainContentPanel.Controls.Add(noteControl);
                noteControl.Dock = DockStyle.Fill;

                // Get notes from database for this category
                var notes = context.Notes
                    .Where(n => n.CategoryId == category.Id && n.UserId == CurrentUser.Id)
                    .OrderByDescending(n => n.CreatedDate)
                    .ToList();

                // Convert to NoteItem objects
                var noteItems = notes.Select(n => new NotesDisplayControl.NoteItem
                {
                    Title = n.Title,
                    Category = category.Name,
                    Content = n.ContentRtf,
                    CreatedDate = n.CreatedDate
                }).ToList();

                // Add header to show current category
                Label lblHeader = new Label();
                lblHeader.Text = $"Notes in category: {category.Name}";
                lblHeader.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
                lblHeader.ForeColor = Color.FromArgb(70, 130, 180);
                lblHeader.Dock = DockStyle.Top;
                lblHeader.Height = 40;
                lblHeader.TextAlign = ContentAlignment.MiddleCenter;
                mainContentPanel.Controls.Add(lblHeader);

                // Add back button
                Button btnBack = new Button();
                btnBack.Text = "← Back to Categories";
                btnBack.Font = new Font("Segoe UI", 9f);
                btnBack.FlatStyle = FlatStyle.Flat;
                btnBack.BackColor = Color.FromArgb(70, 130, 180);
                btnBack.ForeColor = Color.White;
                btnBack.Size = new Size(150, 30);
                btnBack.Location = new Point(10, 5);
                btnBack.Click += (s, e) => btnCategories_Click(this, EventArgs.Empty);
                mainContentPanel.Controls.Add(btnBack);

                // Set and display notes
                noteControl.SetNotes(noteItems);
                noteControl.RefreshDisplay(NotesDisplayControl.ViewMode.Overview);

                // Add label for empty category
                if (!noteItems.Any())
                {
                    Label lblEmpty = new Label();
                    lblEmpty.Text = "No notes in this category";
                    lblEmpty.Font = new Font("Segoe UI", 10f);
                    lblEmpty.ForeColor = Color.Gray;
                    lblEmpty.Dock = DockStyle.Fill;
                    lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
                    mainContentPanel.Controls.Add(lblEmpty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading category notes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// معالج النقر (Click handler) لعنصر في القائمة، يقوم بفتح نافذة محرر ملاحظات جديدة.
        /// </summary>
        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            NoteEditorForm note = new NoteEditorForm(CurrentUser.Id);
            note.Show();
        }

        /// <summary>
        /// يقوم بتهيئة منطق الأزرار الجانبية (Sidebar) وربطها بالدوال المناسبة وتحديث حالة الزر المحدد.
        /// </summary>
        private void InitializeSidebarLogic()
        {
            // Notes Section
            btnNotes.Click += (s, e) =>
            {
                LoadNotes();
                UpdateSelectedButton(btnNotes);
            };

            // Categories Section
            btnCategories.Click += (s, e) =>
            {
                LoadCategories();
                UpdateSelectedButton(btnCategories);
            };

            // Search Section
            btnSearch.Click += (s, e) =>
            {
                InitializeSearchPanel();
                UpdateSelectedButton(btnSearch);
            };

            // Settings Section
            btnSettings.Click += (s, e) =>
            {
                InitializeSettingsPanel();
                UpdateSelectedButton(btnSettings);
            };

            void UpdateSelectedButton(Button selectedButton)
            {
                Color selectedColor = Color.FromArgb(70, 130, 180);
                Color defaultColor = Color.FromArgb(55, 55, 60);

                btnNotes.BackColor = btnNotes == selectedButton ? selectedColor : defaultColor;
                btnCategories.BackColor = btnCategories == selectedButton ? selectedColor : defaultColor;
                btnSearch.BackColor = btnSearch == selectedButton ? selectedColor : defaultColor;
                btnSettings.BackColor = btnSettings == selectedButton ? selectedColor : defaultColor;
            }
        }
        /// <summary>
        /// يقوم بتهيئة منطق القائمة العلوية (Menu Bar) وربط عناصرها بالوظائف الخاصة بها (مثل: إنشاء، حفظ، قص، عرض).
        /// </summary>
        private void InitializeMenuLogic()
        {
            // File Menu
            fileNewNoteMenuItem.Click += (s, e) =>
            {
                var editor = new NoteEditorForm(CurrentUser.Id);
                editor.Show();
            };

            fileSaveMenuItem.Click += (s, e) =>
            {
                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                if (noteControl?.GetSelectedNote() != null)
                {
                    // Save current note
                    context.SaveChanges();
                    Notifications.Notfy("Note saved successfully!", this);
                }
            };

            // Edit Menu
            editToolStripMenuItem.DropDownOpening += (s, e) =>
            {
                var hasSelectedNote = mainContentPanel.Controls.OfType<NotesDisplayControl>()
                    .FirstOrDefault()?.GetSelectedNote() != null;

                // Only enable copy/paste when a note is selected
                // Only enable copy/paste when a note is selected
                // Only enable copy/paste when a note is selected
                cutToolStripMenuItem.Enabled = hasSelectedNote;
                copyToolStripMenuItem.Enabled = hasSelectedNote;
                pasteToolStripMenuItem.Enabled = Clipboard.ContainsText();
            };

            // **ملحوظة:** يوجد تكرار كبير لمعالجات الأحداث (Click handlers) الخاصة بالـ Cut/Copy/Paste في هذا الجزء.
            // تم حذف التكرارات هنا لتجنب إطالة الكود، ولكنها كانت موجودة في الكود الأصلي المرسل.

            // ... (تم حذف التكرارات المماثلة لدالة cutToolStripMenuItem.Click، copyToolStripMenuItem.Click، pasteToolStripMenuItem.Click) ...


            // View Menu
            titleOnlyMenuItem.Click += (s, e) =>
            {
                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                noteControl?.RefreshDisplay(NotesDisplayControl.ViewMode.TitleOnly);
            };

            overviewMenuItem.Click += (s, e) =>
            {
                var noteControl = mainContentPanel.Controls.OfType<NotesDisplayControl>().FirstOrDefault();
                noteControl?.RefreshDisplay(NotesDisplayControl.ViewMode.Overview);
            };

            // Export Menu
            fileExportAsMenuItem.Click += (s, e) =>
            {
                var selectedNote = mainContentPanel.Controls.OfType<NotesDisplayControl>()
                    .FirstOrDefault()?.GetSelectedNote();
                if (selectedNote != null)
                {
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "Rich Text Format|*.rtf|Text File|*.txt|All Files|*.*";
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            File.WriteAllText(sfd.FileName, selectedNote.Content);
                            Notifications.Notfy("Note exported successfully!", this);
                        }
                    }
                }
            };
        }

        /// <summary>
        /// يقوم بتهيئة منطق قائمة المستخدم (User Profile) ومعالجة أحداث النقر على الصورة وتغيير الصورة وتسجيل الخروج.
        /// </summary>
        private void InitializeUserProfileLogic()
        {
            void ShowUserProfileMenu()
            {
                // تحديث معلومات القائمة
                name.Text = CurrentUser.Name;
                emial.Text = CurrentUser.Email;

                // تنظيف وإضافة العناصر
                userProfileMenu.Items.Clear();
                userProfileMenu.Items.AddRange(new ToolStripItem[] {
            name,
            emial,
            new ToolStripSeparator(),
            myAccountMenuItem,
            changePhotoMenuItem,
            new ToolStripSeparator(),
            signOutMenuItem
        });

                // عرض القائمة تحت صورة المستخدم
                var locationPoint = userProfilePicture.PointToScreen(
                    new Point(0, userProfilePicture.Height));
                userProfileMenu.Show(locationPoint);
            }

            // إضافة معالجات الأحداث
            userProfilePicture.Click += (s, e) => ShowUserProfileMenu();

            myAccountMenuItem.Click += (s, e) =>
            {
                var user = context.Users.Find(CurrentUser.Id);
                if (user != null)
                {
                    // عرض معلومات الحساب
                    MessageBox.Show($"Name: {user.Name}\nEmail: {user.Email}\nPhone: {user.Phone}",
                        "Account Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            changePhotoMenuItem.Click += async (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        var user = context.Users.Find(CurrentUser.Id);
                        if (user != null)
                        {
                            user.ImagePath = ofd.FileName;
                            await context.SaveChangesAsync();

                            // تحديث صورة المستخدم
                            if (File.Exists(ofd.FileName))
                                userProfilePicture.ImageLocation = ofd.FileName;

                            Notifications.Notfy("Profile picture updated successfully!", this);
                        }
                    }
                }
            };

            signOutMenuItem.Click += (s, e) =>
            {
                if (MessageBox.Show("Are you sure you want to sign out?",
                    "Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                    Application.Restart();
                }
            };
        }

        /// <summary>
        /// تعرض قائمة المستخدم (User Profile Menu) في الموقع الصحيح أسفل صورة المستخدم.
        /// </summary>
        private void ShowUserProfileMenu()
        {
            try
            {
                // Position menu below profile picture
                var screenPoint = userProfilePicture.PointToScreen(
                    new Point(0, userProfilePicture.Height));
                userProfileMenu.Show(screenPoint);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing profile menu: {ex.Message}");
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
                Panel searchPanel = new Panel();
                searchPanel.Dock = DockStyle.Fill;
                searchPanel.BackColor = Color.FromArgb(248, 249, 250);
                searchPanel.Padding = new Padding(15);

                // Search controls
                TableLayoutPanel searchLayout = new TableLayoutPanel();
                searchLayout.Dock = DockStyle.Top;
                searchLayout.ColumnCount = 3;
                searchLayout.RowCount = 1;
                searchLayout.Height = 40;

                ComboBox cbSearchType = new ComboBox();
                cbSearchType.Items.AddRange(new string[] { "Title", "Content", "Category", "Date" });
                cbSearchType.SelectedIndex = 0;
                cbSearchType.Width = 150;

                TextBox txtSearch = new TextBox();
                txtSearch.PlaceholderText = "Enter search term...";
                txtSearch.Width = 300;

                Button btnDoSearch = new Button();
                btnDoSearch.Text = "Search";
                btnDoSearch.BackColor = Color.FromArgb(70, 130, 180);
                btnDoSearch.ForeColor = Color.White;
                btnDoSearch.Width = 100;

                FlowLayoutPanel resultsPanel = new FlowLayoutPanel();
                resultsPanel.Dock = DockStyle.Fill;
                resultsPanel.AutoScroll = true;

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
                MessageBox.Show($"Error initializing search panel: {ex.Message}");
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
                Panel settingsPanel = new Panel();
                settingsPanel.Dock = DockStyle.Fill;
                settingsPanel.BackColor = Color.FromArgb(248, 249, 250);
                settingsPanel.Padding = new Padding(20);

                TableLayoutPanel settingsLayout = new TableLayoutPanel();
                settingsLayout.Dock = DockStyle.Top;
                settingsLayout.AutoSize = true;
                settingsLayout.ColumnCount = 2;
                settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
                settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));

                // Settings options
                AddSettingRow(settingsLayout, "Default View:", CreateViewComboBox());
                AddSettingRow(settingsLayout, "Auto-Save:", CreateCheckBox("Enable auto-save every 5 minutes"));
                AddSettingRow(settingsLayout, "Theme:", CreateThemeComboBox());
                AddSettingRow(settingsLayout, "Font Size:", CreateFontSizeComboBox());
                AddSettingRow(settingsLayout, "Language:", CreateLanguageComboBox());

                Button btnSaveSettings = new Button();
                btnSaveSettings.Text = "Save Settings";
                btnSaveSettings.BackColor = Color.FromArgb(70, 130, 180);
                btnSaveSettings.ForeColor = Color.White;
                btnSaveSettings.Size = new Size(120, 35);
                btnSaveSettings.Click += (s, e) => SaveSettings();

                settingsPanel.Controls.Add(btnSaveSettings);
                settingsPanel.Controls.Add(settingsLayout);
                mainContentPanel.Controls.Add(settingsPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing settings panel: {ex.Message}");
            }
        }/// <summary>
         /// ينفذ عملية البحث عن الملاحظات بناءً على النص ونوع البحث المحدد (العنوان، المحتوى، الفئة، التاريخ)
         /// ويعرض النتائج في FlowLayoutPanel.
         /// </summary>
        private void PerformSearch(string searchText, string searchType, FlowLayoutPanel resultsPanel)
        {
            try
            {
                resultsPanel.Controls.Clear();
                if (string.IsNullOrEmpty(searchText)) return;

                var notes = context.Notes
                    .Include(n => n.Category)
                    .Where(n => n.UserId == CurrentUser.Id);

                switch (searchType)
                {
                    case "Title":
                        notes = notes.Where(n => n.Title.Contains(searchText));
                        break;
                    case "Content":
                        notes = notes.Where(n => n.ContentRtf.Contains(searchText));
                        break;
                    case "Category":
                        notes = notes.Where(n => n.Category.Name.Contains(searchText));
                        break;
                    case "Date":
                        if (DateTime.TryParse(searchText, out DateTime searchDate))
                        {
                            notes = notes.Where(n => n.CreatedDate.Date == searchDate.Date);
                        }
                        break;
                }

                var results = notes.ToList();
                foreach (var note in results)
                {
                    var notePanel = CreateSearchResultPanel(note);
                    resultsPanel.Controls.Add(notePanel);
                }

                if (!results.Any())
                {
                    Label lblNoResults = new Label();
                    lblNoResults.Text = "No results found";
                    lblNoResults.AutoSize = true;
                    lblNoResults.ForeColor = Color.Gray;
                    resultsPanel.Controls.Add(lblNoResults);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error performing search: {ex.Message}");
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
                Notifications.Notfy("Settings saved successfully!", this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving settings: {ex.Message}");
            }
        }

        /// <summary>
        /// تقوم بتهيئة شريط الأدوات (Toolbar) الرئيسي، وتعيين أيقونات ToolStripItems، وإضافة معالجات النقر (Click handlers) لكل زر.
        /// </summary>
        private void InitializeToolbar()
        {
            try
            {
                // 1. Save Button (💾)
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
                            Notifications.Notfy("Document saved successfully!", this);
                        }
                    };
                    toolStripMenuItem16.Tag = true;
                }

                // 2. New Document Button (📄)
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

                // 3. Open Button (📂)
                if (toolStripMenuItem18 != null && toolStripMenuItem18.Tag == null)
                {
                    toolStripMenuItem18.Text = "📂";
                    toolStripMenuItem18.ToolTipText = "Open existing document";
                    toolStripMenuItem18.Click += (s, e) => LoadNotes();
                    toolStripMenuItem18.Tag = true;
                }

                // 4. Export Button (⬇)
                if (toolStripMenuItem19 != null && toolStripMenuItem19.Tag == null)
                {
                    toolStripMenuItem19.Text = "⬇";
                    toolStripMenuItem19.ToolTipText = "Export document";
                    toolStripMenuItem19.Click += (s, e) => ExportCurrentNote();
                    toolStripMenuItem19.Tag = true;
                }

                // 5. Copy Button (📋)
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
                            Notifications.Notfy("Content copied to clipboard", this);
                        }
                    };
                    toolStripMenuItem20.Tag = true;
                }

                // 6. Sort Button (🔄)
                if (toolSortBy != null && toolSortBy.Tag == null)
                {
                    toolSortBy.Text = "🔄";
                    toolSortBy.DropDownItems.Clear();

                    // Add sort options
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

                // 7. View Type (👁)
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

                // 8. Print Button (🖨)
                if (toolStripMenuItem25 != null && toolStripMenuItem25.Tag == null)
                {
                    toolStripMenuItem25.Text = "🖨";
                    toolStripMenuItem25.ToolTipText = "Print document";
                    toolStripMenuItem25.Click += (s, e) => PrintCurrentNote();
                    toolStripMenuItem25.Tag = true;
                }

                // 9. Search Control (🔍)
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

                    // Enable search on Enter key
                    toolStripTextBox1.KeyDown += (s, e) =>
                    {
                        if (e.KeyCode == Keys.Enter)
                            toolSearchButton.PerformClick();
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing toolbar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Rich Text Format|*.rtf|Text File|*.txt|PDF File|*.pdf|All Files|*.*";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        string ext = Path.GetExtension(sfd.FileName).ToLower();
                        switch (ext)
                        {
                            case ".pdf":
                                // Implement PDF export
                                break;
                            case ".rtf":
                                File.WriteAllText(sfd.FileName, selectedNote.Content);
                                break;
                            default:
                                File.WriteAllText(sfd.FileName, selectedNote.Content);
                                break;
                        }
                        Notifications.Notfy($"Note exported successfully as {ext}!", this);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting note: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        Notifications.Notfy("Document sent to printer", this);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing note: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            IOrderedEnumerable<NotesDisplayControl.NoteItem> sortedNotes;

            switch (field.ToLower())
            {
                case "title":
                    sortedNotes = ascending ?
                        notes.OrderBy(n => n.Title) :
                        notes.OrderByDescending(n => n.Title);
                    break;
                case "date":
                    sortedNotes = ascending ?
                        notes.OrderBy(n => n.CreatedDate) :
                        notes.OrderByDescending(n => n.CreatedDate);
                    break;
                case "category":
                    sortedNotes = ascending ?
                        notes.OrderBy(n => n.Category) :
                        notes.OrderByDescending(n => n.Category);
                    break;
                default:
                    return;
            }

            control.SetNotes(sortedNotes.ToList());
            control.RefreshDisplay(control.CurrentViewMode);

            string direction = ascending ? "ascending" : "descending";
            Notifications.Notfy($"Notes sorted by {field} in {direction} order", this);
        }

        private void SortByFunc(object sender, EventArgs e)
        {
            menuItem_Click(sender , e);
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            if (item == null) return;

            // حاول الأول نحول الـ Tag لرقم
            if (int.TryParse(item.Tag?.ToString(), out int sortBy))
            {
                Utilities.UseSortBy.SortByThat = sortBy;
                LoadNotes((SortByThatItems)sortBy);
                return;
            }

            // لو Tag نص، نجرب نحولها للـ Enum مباشرة
            if (Enum.TryParse<SortByThatItems>(item.Tag?.ToString(), true, out var sortEnum))
            {
                Utilities.UseSortBy.SortByThat = (int)sortEnum;
                LoadNotes(sortEnum);
                return;
            }

            // إذا Tag مش معروف، نخلي الافتراضي Title
            Utilities.UseSortBy.SortByThat = (int)SortByThatItems.Title;
            LoadNotes(SortByThatItems.Title);
        }


        private void ViewHowFunc(object sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            Utilities.UseSortBy.ViewHow = int.Parse(item?.Tag?.ToString()!);

        }

        private void toolAscenOrDescen_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = (ToolStripMenuItem)sender;
            Utilities.UseSortBy.SortTybe = clickedItem;

            if (mainContentPanel == null || mainContentPanel.Controls.Count == 0)
                return;

            // 👇 نتأكد من قيمة Tag ونبدلها، الافتراضي true (تصاعدي)
            bool isAsc;
            if (clickedItem.Tag is bool current)
            {
                isAsc = !current; // نبدل القيمة
            }
            else
            {
                isAsc = true; // لو Tag مش موجود أو مش bool
            }

            // نحدث النص والـ Tag
            clickedItem.Text = isAsc ? "🔼 Asce" : "🔽 Desc";
            clickedItem.Tag = isAsc;

            // نرتب الكنترولات
            var controls = mainContentPanel.Controls.Cast<Control>().ToList();
            var sorted = isAsc
                ? controls.OrderBy(c => c.Text).ToList()
                : controls.OrderByDescending(c => c.Text).ToList();

            mainContentPanel.SuspendLayout();
            mainContentPanel.Controls.Clear();

            foreach (var ctrl in sorted)
                mainContentPanel.Controls.Add(ctrl);

            mainContentPanel.ResumeLayout();
        }


        private void toolStripMenuItem24_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            ViewHowFunc(sender, e);
            if (item.Tag.ToString() == "List")
                item.Tag = "Grid";
            else
                item.Tag = "List";
        }

        private void toolStripMenuItem25_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            int num = int.Parse(item.Tag.ToString()) + 1;
            if(num == 5)
            {
                num = 1;
            }

            ViewTypeFunc(item, e);
        }

        private void ViewTypeFunc(object sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;
            Utilities.UseSortBy.ViewType = (ViewTypeItems)item.Tag;

        }


        private void menuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem == null) return;

            // نحاول نجيب العناصر اللي في نفس القائمة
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
                foreach (var item in siblings)
                {
                    if (item is ToolStripMenuItem menuItem)
                    {
                        menuItem.Checked = false; // نلغي الصح من كل العناصر
                    }
                }
            }

            // نفعل الصح للعنصر اللي اتضغط عليه
            clickedItem.Checked = true;
        }





    }


}
