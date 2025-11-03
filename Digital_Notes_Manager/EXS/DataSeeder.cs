using Digital_Notes_Manager.EXS;
using Digital_Notes_Manager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digital_Notes_Manager.EXS
{
    internal class DataSeeder
    {
        private DigitalNotesManagerSystemDBContext _context;
        private int id;

        public DataSeeder(DigitalNotesManagerSystemDBContext context, User user)
        {
            _context = context;
            id = user.Id;
        }

        public void Seed()
        {
            // ✅ لو مفيش كاتيجوريز أضفهم
            if (!_context.Categories.Any(c => c.UserId == id))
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
            // ✅ Add notes if not exist
            if (!_context.Notes.Any(n => n.UserId == id))
            {
                var categories = _context.Categories.ToList();
                var rnd = new Random();

                var notes = new List<Note>
                {
                    new Note { Title = "Work Plan", ContentRtf = "{\\rtf1\\ansi\\deff0 Task breakdown for Q1 goals.}", CreatedDate = DateTime.Now.AddDays(-1), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Meeting Summary", ContentRtf = "{\\rtf1\\ansi\\deff0 Key points from client meeting.}", CreatedDate = DateTime.Now.AddDays(-2), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Study Schedule", ContentRtf = "{\\rtf1\\ansi\\deff0 Weekly study plan for SQL and C#.}", CreatedDate = DateTime.Now.AddDays(-3), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "Project Roadmap", ContentRtf = "{\\rtf1\\ansi\\deff0 Steps for building the Notes Manager app.}", CreatedDate = DateTime.Now.AddDays(-4), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "App UI Ideas", ContentRtf = "{\\rtf1\\ansi\\deff0 Grid vs List view mockups.}", CreatedDate = DateTime.Now.AddDays(-5), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Personal Goals", ContentRtf = "{\\rtf1\\ansi\\deff0 Improve time management skills.}", CreatedDate = DateTime.Now.AddDays(-6), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Budget Plan", ContentRtf = "{\\rtf1\\ansi\\deff0 Monthly expense tracking.}", CreatedDate = DateTime.Now.AddDays(-7), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "C# Tips", ContentRtf = "{\\rtf1\\ansi\\deff0 Use async/await properly in WinForms.}", CreatedDate = DateTime.Now.AddDays(-8), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "UI Color Ideas", ContentRtf = "{\\rtf1\\ansi\\deff0 Try dark mode design.}", CreatedDate = DateTime.Now.AddDays(-9), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Exam Notes", ContentRtf = "{\\rtf1\\ansi\\deff0 Review SQL joins and LINQ basics.}", CreatedDate = DateTime.Now.AddDays(-10), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "Project Checklist", ContentRtf = "{\\rtf1\\ansi\\deff0 Add CRUD operations for notes.}", CreatedDate = DateTime.Now.AddDays(-11), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "Client Feedback", ContentRtf = "{\\rtf1\\ansi\\deff0 Implement search filter in dashboard.}", CreatedDate = DateTime.Now.AddDays(-12), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Book Summary", ContentRtf = "{\\rtf1\\ansi\\deff0 Notes from 'Clean Code' chapters 1-3.}", CreatedDate = DateTime.Now.AddDays(-13), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "App Logo Concepts", ContentRtf = "{\\rtf1\\ansi\\deff0 Sketch minimal note icon ideas.}", CreatedDate = DateTime.Now.AddDays(-14), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Meeting Agenda", ContentRtf = "{\\rtf1\\ansi\\deff0 Discuss feature priorities.}", CreatedDate = DateTime.Now.AddDays(-15), UserId = id, CategoryId = categories[0].Id },
                    new Note { Title = "Bug List", ContentRtf = "{\\rtf1\\ansi\\deff0 Fix note duplication issue.}", CreatedDate = DateTime.Now.AddDays(-16), UserId = id, CategoryId = categories[2].Id },
                    new Note { Title = "Future Features", ContentRtf = "{\\rtf1\\ansi\\deff0 Add cloud sync and user themes.}", CreatedDate = DateTime.Now.AddDays(-17), UserId = id, CategoryId = categories[3].Id },
                    new Note { Title = "Personal Reflection", ContentRtf = "{\\rtf1\\ansi\\deff0 Week summary and achievements.}", CreatedDate = DateTime.Now.AddDays(-18), UserId = id, CategoryId = categories[4].Id },
                    new Note { Title = "Coding Practices", ContentRtf = "{\\rtf1\\ansi\\deff0 Follow SOLID principles in project.}", CreatedDate = DateTime.Now.AddDays(-19), UserId = id, CategoryId = categories[1].Id },
                    new Note { Title = "Team Notes", ContentRtf = "{\\rtf1\\ansi\\deff0 Share progress in daily standup.}", CreatedDate = DateTime.Now.AddDays(-20), UserId = id, CategoryId = categories[0].Id }
                };

                _context.Notes.AddRange(notes);
                _context.SaveChanges();
            }
        }
    }
}