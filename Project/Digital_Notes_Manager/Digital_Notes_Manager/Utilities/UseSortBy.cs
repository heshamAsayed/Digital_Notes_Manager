using Digital_Notes_Manager.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Notes_Manager.Utilities
{
    public enum SortByThatItems
    {
        Title = 1,
        Category = 2,
        Date = 3,
        Contented = 4,
    }

    public enum ViewHowItems
    {
        List = 1,
        Grid = 2,
    }
    public enum ViewTypeItems
    {
        Titleonly = 1,
        OverView = 2,
        Complex = 3,
        Full = 4
    }
    public static class UseSortBy
    {
        public static ToolStripMenuItem SortTybe { get; set; } = new ToolStripMenuItem();
        public static int SortByThat {  get; set; }       
        public static int ViewHow { get; set; }
        public static ViewTypeItems ViewType { get; set; }
        public static Panel mainContentPanel { get; set; }
        public static bool IsAsc()
        {
            try
            {
                // نحاول نقرأ القيمة كـ Boolean
                if (SortTybe.Tag is bool isAsc)
                {
                    SortTybe.Text = isAsc ? "🔼 Asce" : "🔽 Desc";
                    return isAsc;
                }

                // نحاول نحول النص إذا كان مكتوب Ascending أو Descending
                string tagValue = SortTybe.Tag?.ToString()?.Trim().ToLower();

                if (tagValue == "ascending" || tagValue == "asce")
                {
                    SortTybe.Text = "🔼 Asce";
                    SortTybe.Tag = true;
                    return true;
                }
                else if (tagValue == "descending" || tagValue == "desc")
                {
                    SortTybe.Text = "🔽 Desc";
                    SortTybe.Tag = false;
                    return false;
                }

                // القيمة مش معروفة، نخلي الافتراضي تصاعدي
                SortTybe.Text = "🔼 Asce";
                SortTybe.Tag = true;
                return true;
            }
            catch
            {
                // في أي خطأ نرجع الافتراضي
                SortTybe.Text = "🔼 Asce";
                SortTybe.Tag = true;
                return true;
            }
        }
        public static int CurrentViewMode { get; set; } = 1;
 

        public static List<Note>? SortBy(object obj, SortByThatItems? item)//,out List<Note> query)
        {
            //MessageBox.Show("In SortBy");

            //if (item == null)
            //    return null;

            var context = obj as DigitalNotesManagerSystemDBContext;
                //MessageBox.Show("is Null context.");
            if (context == null)
            {
                return null;
            }

            bool isAsc = IsAsc(); 

            List<Note> query = context.Notes.Include(n => n.Category).ToList();

            switch (item)
            {
                case SortByThatItems.Title:
                    query = isAsc ? query.OrderBy(n => n.Title).ToList()
                                  : query.OrderByDescending(n => n.Title).ToList();
                    break;

                case SortByThatItems.Category:
                    query = isAsc ? query.OrderBy(n => n.Category != null ? n.Category.Name : "").ToList()
                                  : query.OrderByDescending(n => n.Category != null ? n.Category.Name : "").ToList();
                    break;

                case SortByThatItems.Date:
                    query = isAsc ? query.OrderBy(n => n.CreatedDate).ToList()
                                  : query.OrderByDescending(n => n.CreatedDate).ToList();
                    break;

                case SortByThatItems.Contented:
                    query = isAsc ? query.OrderBy(n => n.ContentRtf.Length).ToList()
                                  : query.OrderByDescending(n => n.ContentRtf.Length).ToList();
                    break;

                default:
                    query = query.OrderBy(n => n.Title).ToList();
                    break ;
            }

            return query;
        }


        //public static void SortBy(object obj, SortByThatItems item)
        //{
        //    var context = obj as DigitalNotesManagerSystemDBContext;
        //    if (context == null || mainContentPanel == null)
        //        return;

        //    // 🧹 تنظيف جميع العناصر القديمة من الـ Panel
        //    mainContentPanel.Controls.Clear();

        //    // 🔹 الاستعلام الأساسي
        //    IQueryable<Note> query = context.Notes;

        //    // 🔹 الترتيب حسب نوع العنصر
        //    switch (item)
        //    {
        //        case SortByThatItems.Title:
        //            query = query.OrderBy(n => n.Title);
        //            break;

        //        case SortByThatItems.Category:
        //            query = query.OrderBy(n => n.Category.Name);
        //            break;

        //        case SortByThatItems.Date:
        //            query = query.OrderByDescending(n => n.CreatedDate);
        //            break;

        //        case SortByThatItems.Contented:
        //            query = query.OrderBy(n => n.Content.Length);
        //            break;

        //        default:
        //            query = query.OrderBy(n => n.Id);
        //            break;
        //    }

        //    // 📋 تحميل النتايج بعد الترتيب
        //    var sortedNotes = query.ToList();

        //    DisplayNotes(sortedNotes);
        //}


        //private static void DisplayNotes(List<Note> notes)
        //{
        //    foreach (var note in notes)
        //    {
        //        Label lbl = new Label
        //        {
        //            Text = $"{note.Title} - {note.Category?.Name} - {note.CreatedDate:d}",
        //            AutoSize = true,
        //            Padding = new Padding(5)
        //        };
        //        mainContentPanel.Controls.Add(lbl);
        //    }
        //}
    }
}