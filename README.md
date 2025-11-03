# Digital Notes Manager

A feature-rich Windows Forms application for managing digital notes with advanced organization and customization capabilities.

## Features

### Core Functionality

#### Notes Management
- Create, edit, and delete notes with rich text formatting
- RTF content support for formatted text
- Due dates for task-like notes
- Background images support for notes
- Auto-save functionality
- Export notes to various formats (RTF, TXT)

#### Organization
- Category-based organization
- Multiple view modes:
  - Title Only
  - Overview
  - Complex
  - Full
- Flexible sorting options:
  - By Title
  - By Category
  - By Date
  - By Content Size
- Ascending/Descending sort order
- List and Grid view layouts

#### Search Capabilities
- Search by:
  - Title
  - Content
  - Category
  - Date
- Real-time search results
- Categorized search results display

#### User Management
- User profiles with:
  - Name
  - Email
  - Profile picture
  - Password protection
- Session management
- Profile customization

### UI Features

#### Dashboard
- Clean, modern interface
- Collapsible sidebar
- Quick access toolbar
- Status indicators
- Note count display
- Category cards view

#### Notifications
- Custom notification system
- Semi-transparent overlays
- Timed notifications
- Status updates

#### Settings
- Default view customization
- Auto-save configuration
- Theme selection
- Font size options
- Language preferences

## Technical Details

### Architecture

#### Project Structure
```
Digital_Notes_Manager/
│
├── .gitignore
├── README.md
├── Digital_Notes_Manager.sln
│
└── Digital_Notes_Manager/
    │   Program.cs
    │   Digital_Notes_Manager.csproj
    │   Digital_Notes_Manager.csproj.user
    │
    ├── ContainerForm.cs
    ├── ContainerForm.Designer.cs
    ├── ContainerForm.resx
    ├── ForgotPasswordForm.cs
    ├── ForgotPasswordForm.resx
    ├── FormattingForm.cs
    ├── FormattingForm.Designer.cs
    ├── FormattingForm.resx
    ├── LoginForm.cs
    ├── LoginForm.Designer.cs
    ├── LoginForm.resx
    ├── MainForm_Dashboard.cs
    ├── MainForm_Dashboard.Designer.cs
    ├── MainForm_Dashboard.resx
    ├── NoteEditorForm.cs
    ├── NoteEditorForm.Designer.cs
    ├── NoteEditorForm.resx
    ├── NotesList.cs
    ├── NotesList.Designer.cs
    ├── NotesList.resx
    ├── RegisterForm.cs
    ├── RegisterForm.Designer.cs
    ├── RegisterForm.resx
    ├── VerificationCodeForm.cs
    ├── VerificationCodeForm.resx
    │
    ├── BuddyClasses/
    │   └── UserValidate.cs
    │
    ├── EXS/
    │   ├── DataSeeder.cs
    │   ├── DataSeeder_V2.cs
    │   └── DataSeeder_V3.cs
    │
    ├── Migrations/
    │   ├── 20251013230257_InialMigration.cs
    │   ├── .........
    │   └── DigitalNotesManagerSystemDBContextModelSnapshot.cs
    │
    ├── Models/
    │   ├── Category.cs
    │   ├── DigitalNotesManagerSystemDBContext.cs
    │   ├── Note.cs
    │   └── User.cs
    │
    ├── MyControllers/
    │   ├── NotesDisplayControl.cs
    │   └── NotesDisplayControl.resx
    │
    ├── Properties/
    │   ├── Resources.Designer.cs
    │   └── Resources.resx
    │
    ├── Resources/
    │   ├── default_user.png
    │   ├── hide.png
    │   ├── view.png
    │   ├── araby ai October 06 2025 at 11-58-37 PM.jpeg
    │   ├── araby_ai_October_06_2025_at_11-58-37_PM-removebg-preview.png
    │   └── araby_ai_October_06_2025_at_11-58-39_PM-removebg-preview.png
    │
    ├── Utilities/
    │   ├── ModernProfilePanel.cs
    │   ├── Notifications.cs
    │   ├── ResizeClass.cs
    │   ├── ResizePureDotNet.cs
    │   ├── ResizeWinApi.cs
    │   └── UseSortBy.cs
    │
    └── Valaidation/
        ├── FullNameAttribute.cs
        └── PasswordAttribute.cs

```


#### Database Schema
- Users Table
  - Id (PK)
  - Name
  - Email
  - Password
  - Phone (optional)
  - ImagePath (optional)

- Notes Table
  - Id (PK)
  - Title
  - ContentRtf
  - CreatedDate
  - ModifiedDate
  - DueDate (optional)
  - BackgroundImage (optional)
  - UserId (FK)
  - CategoryId (FK)

- Categories Table
  - Id (PK)
  - Name
  - Notes (Navigation Property)

### Technologies Used
- .NET 8.0
- Windows Forms
- Entity Framework Core 9.0.9
- Microsoft SQL Server
- C# 12.0

## Future Enhancements

### Planned Features
1. **Collaboration**
   - Note sharing
   - Real-time collaboration
   - Comments system

2. **Advanced Organization**
   - Tags system
   - Smart folders
   - Advanced filters

3. **Media Support**
   - Image attachments
   - File attachments
   - Voice notes

4. **Sync & Backup**
   - Cloud synchronization
   - Automatic backups
   - Version history

5. **UI Enhancements**
   - Dark mode
   - Custom themes
   - Keyboard shortcuts
   - Gesture support

6. **Security**
   - End-to-end encryption
   - Two-factor authentication
   - Note encryption

7. **Integration**
   - Calendar integration
   - Email integration
   - Third-party app connections

### Development Guidelines

#### Adding New Features

1. **Follow Existing Patterns**
   - Use the established MVVM-like pattern
   - Keep UI logic in form classes
   - Business logic in appropriate utilities
   - Data models in Models namespace

2. **Database Changes**
   - Add migrations using EF Core
   - Update context class
   - Follow existing naming conventions

3. **UI Components**
   - Maintain consistent styling
   - Use existing color schemes
   - Follow established control patterns

4. **Code Organization**
   - Group related functionality
   - Use proper namespacing
   - Keep forms focused and specific

#### Code Style

```csharp
// Example of proper code style
public class NewFeature
{
    // Private fields
    private readonly DigitalNotesManagerSystemDBContext _context;
    private const int DEFAULT_TIMEOUT = 3000;

    // Public properties
    public string FeatureName { get; set; }

    // Constructor
    public NewFeature(DigitalNotesManagerSystemDBContext context)
    {
        _context = context;
    }

    // Public methods
    public async Task ExecuteFeatureAsync()
    {
        try
        {
            // Implementation
        }
        catch (Exception ex)
        {
            // Error handling
            MessageBox.Show($"Error: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
```

## Getting Started

### Prerequisites
- Visual Studio 2022 or later
- .NET 8.0 SDK
- SQL Server 2019 or later

### Setup
1. Clone the repository
2. Open the solution in Visual Studio
3. Update the connection string in `DigitalNotesManagerSystemDBContext`
4. Run Entity Framework migrations:
   ```
   Update-Database
   ```
5. Build and run the application

### Configuration
- Database connection in `DigitalNotesManagerSystemDBContext`
- Default settings in `App.config`
- UI customization in respective form files

## Contributing
1. Fork the repository
2. Create your feature branch
3. Commit your changes
4. Push to the branch
5. Create a pull request

## Project Structure Best Practices
1. Keep forms focused on single responsibilities
2. Use utilities for shared functionality
3. Maintain clean separation of concerns
4. Document complex logic
5. Include error handling
6. Follow naming conventions

## License
[MIT License](LICENSE)