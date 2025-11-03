using Digital_Notes_Manager.EXS;
using Digital_Notes_Manager.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Digital_Notes_Manager.EXS
{
    internal class DataSeeder_V2
    {
        private readonly DigitalNotesManagerSystemDBContext _context;
        private readonly int id;

        public DataSeeder_V2(DigitalNotesManagerSystemDBContext context, User user)
        {
            _context = context;
            id = user.Id;
        }

        public void Seed()
        {
            // ✅ Add Categories if not exist
            if (!_context.Categories.Any(n => n.UserId == id))
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Work", UserId = id },
                    new Category { Name = "Study", UserId = id },
                    new Category { Name = "Projects", UserId = id },
                    new Category { Name = "Ideas", UserId = id },
                    new Category { Name = "Personal Notes", UserId = id }
                };

                _context.Categories.AddRange(categories);
                _context.SaveChanges();
            }

            // ✅ Add 20 new Notes if not exist
            if (!_context.Notes.Any(n => n.UserId == id))
            {
                var categories = _context.Categories.ToList();
                var rnd = new Random();

                var notes = new List<Note>
                {
                    new Note { Title = "Weekly Goals", ContentRtf = "{\\rtf1\\ansi\\deff0 Focus on improving UI responsiveness.}", CreatedDate = DateTime.Now.AddDays(-1), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Learning Plan", ContentRtf = "{\\rtf1\\ansi\\deff0 Complete ASP.NET tutorials and build API demo.}", CreatedDate = DateTime.Now.AddDays(-2), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "Project Design", ContentRtf = "{\\rtf1\\ansi\\deff0 Create class diagrams for Digital Notes Manager.}", CreatedDate = DateTime.Now.AddDays(-3), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "UI Brainstorm", ContentRtf = "{\\rtf1\\ansi\\deff0 Test different color palettes for dark mode.}", CreatedDate = DateTime.Now.AddDays(-4), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Daily Reflection", ContentRtf = "{\\rtf1\\ansi\\deff0 Track what went well today.}", CreatedDate = DateTime.Now.AddDays(-5), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Meeting Notes", ContentRtf = "{\\rtf1\\ansi\\deff0 Discuss UI layout and performance.}", CreatedDate = DateTime.Now.AddDays(-6), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Reading Summary", ContentRtf = "{\\rtf1\\ansi\\deff0 Summarize Clean Architecture book.}", CreatedDate = DateTime.Now.AddDays(-7), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "Project Tasks", ContentRtf = "{\\rtf1\\ansi\\deff0 Implement search and sorting functionality.}", CreatedDate = DateTime.Now.AddDays(-8), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "App Enhancements", ContentRtf = "{\\rtf1\\ansi\\deff0 Add auto-save feature to notes.}", CreatedDate = DateTime.Now.AddDays(-9), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "UI Animation Ideas", ContentRtf = "{\\rtf1\\ansi\\deff0 Smooth fade transitions between panels.}", CreatedDate = DateTime.Now.AddDays(-10), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Fitness Tracker", ContentRtf = "{\\rtf1\\ansi\\deff0 Log daily exercise and calorie count.}", CreatedDate = DateTime.Now.AddDays(-11), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Sprint Planning", ContentRtf = "{\\rtf1\\ansi\\deff0 Define tasks for the upcoming sprint.}", CreatedDate = DateTime.Now.AddDays(-12), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Study Notes", ContentRtf = "{\\rtf1\\ansi\\deff0 Recap LINQ and Entity Framework basics.}", CreatedDate = DateTime.Now.AddDays(-13), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "Feature Proposal", ContentRtf = "{\\rtf1\\ansi\\deff0 Add category color tags to UI.}", CreatedDate = DateTime.Now.AddDays(-14), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Expense Log", ContentRtf = "{\\rtf1\\ansi\\deff0 Track software subscriptions and renewals.}", CreatedDate = DateTime.Now.AddDays(-15), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Bug Tracker", ContentRtf = "{\\rtf1\\ansi\\deff0 Fix null reference exception on load.}", CreatedDate = DateTime.Now.AddDays(-16), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "Inspiration Notes", ContentRtf = "{\\rtf1\\ansi\\deff0 Quotes about productivity and design.}", CreatedDate = DateTime.Now.AddDays(-17), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Weekend Plan", ContentRtf = "{\\rtf1\\ansi\\deff0 Relax, read, and finish pending learning goals.}", CreatedDate = DateTime.Now.AddDays(-18), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Development Log", ContentRtf = "{\\rtf1\\ansi\\deff0 Document all code changes daily.}", CreatedDate = DateTime.Now.AddDays(-19), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "Team Feedback", ContentRtf = "{\\rtf1\\ansi\\deff0 Review peer progress and suggest improvements.}", CreatedDate = DateTime.Now.AddDays(-20), UserId = id, CategoryId = categories[0].Id }
                };

                _context.Notes.AddRange(notes);
                _context.SaveChanges();
            }
        }
    }
}
