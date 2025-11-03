using Digital_Notes_Manager.EXS;
using Digital_Notes_Manager.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Digital_Notes_Manager.EXS
{
    internal class DataSeeder_V3
    {
        private readonly DigitalNotesManagerSystemDBContext _context;
        private readonly int id;

        public DataSeeder_V3(DigitalNotesManagerSystemDBContext context, User user)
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
                    new Category { Name = "Learning", UserId = id },
                    new Category { Name = "Projects", UserId = id },
                    new Category { Name = "Inspiration", UserId = id },
                    new Category { Name = "Personal", UserId = id }
                };

                _context.Categories.AddRange(categories);
                _context.SaveChanges();
            }

            // ✅ Add 20 completely new Notes
            if (!_context.Notes.Any(n => n.UserId == id))
            {
                var categories = _context.Categories.ToList();

                var notes = new List<Note>
                {
                    new Note { Title = "Weekly Report", ContentRtf = "{\\rtf1\\ansi\\deff0 Prepare summary for project milestones.}", CreatedDate = DateTime.Now.AddDays(-1), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Task Delegation", ContentRtf = "{\\rtf1\\ansi\\deff0 Assign frontend tasks to the UI team.}", CreatedDate = DateTime.Now.AddDays(-2), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "New Course Plan", ContentRtf = "{\\rtf1\\ansi\\deff0 Schedule time for learning .NET MAUI.}", CreatedDate = DateTime.Now.AddDays(-3), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "EF Core Deep Dive", ContentRtf = "{\\rtf1\\ansi\\deff0 Explore advanced features like lazy loading and tracking.}", CreatedDate = DateTime.Now.AddDays(-4), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "App Deployment", ContentRtf = "{\\rtf1\\ansi\\deff0 Test publishing setup on different machines.}", CreatedDate = DateTime.Now.AddDays(-5), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "Bug Investigation", ContentRtf = "{\\rtf1\\ansi\\deff0 Analyze app crash on opening old notes.}", CreatedDate = DateTime.Now.AddDays(-6), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "UI Inspiration", ContentRtf = "{\\rtf1\\ansi\\deff0 Explore minimalist note-taking layouts on Dribbble.}", CreatedDate = DateTime.Now.AddDays(-7), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Motivational Quote", ContentRtf = "{\\rtf1\\ansi\\deff0 'Discipline beats motivation every time.'}", CreatedDate = DateTime.Now.AddDays(-8), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Personal Budget", ContentRtf = "{\\rtf1\\ansi\\deff0 List monthly expenses and track savings.}", CreatedDate = DateTime.Now.AddDays(-9), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Health Routine", ContentRtf = "{\\rtf1\\ansi\\deff0 Walk 30 minutes daily and avoid screen before sleep.}", CreatedDate = DateTime.Now.AddDays(-10), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Work Strategy", ContentRtf = "{\\rtf1\\ansi\\deff0 Focus on one module per day for deep work.}", CreatedDate = DateTime.Now.AddDays(-11), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Learning Checklist", ContentRtf = "{\\rtf1\\ansi\\deff0 Cover Design Patterns and Refactoring.}", CreatedDate = DateTime.Now.AddDays(-12), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "Project Optimization", ContentRtf = "{\\rtf1\\ansi\\deff0 Reduce loading time by caching queries.}", CreatedDate = DateTime.Now.AddDays(-13), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "Design Sketches", ContentRtf = "{\\rtf1\\ansi\\deff0 Try neumorphism for sidebar buttons.}", CreatedDate = DateTime.Now.AddDays(-14), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Daily Journal", ContentRtf = "{\\rtf1\\ansi\\deff0 Reflect on challenges faced and lessons learned.}", CreatedDate = DateTime.Now.AddDays(-15), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Client Review", ContentRtf = "{\\rtf1\\ansi\\deff0 Collect feedback from beta testers.}", CreatedDate = DateTime.Now.AddDays(-16), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "New Concept", ContentRtf = "{\\rtf1\\ansi\\deff0 Add quick-access toolbar for pinned notes.}", CreatedDate = DateTime.Now.AddDays(-17), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "Motivational Ideas", ContentRtf = "{\\rtf1\\ansi\\deff0 Read one chapter of Atomic Habits every night.}", CreatedDate = DateTime.Now.AddDays(-18), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Relax Plan", ContentRtf = "{\\rtf1\\ansi\\deff0 Take a short weekend trip to recharge.}", CreatedDate = DateTime.Now.AddDays(-19), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Team Collaboration", ContentRtf = "{\\rtf1\\ansi\\deff0 Organize shared document space for project updates.}", CreatedDate = DateTime.Now.AddDays(-20), UserId = id, CategoryId = categories[0].Id }
                };

                _context.Notes.AddRange(notes);
                _context.SaveChanges();
            }
        }
    }
}
