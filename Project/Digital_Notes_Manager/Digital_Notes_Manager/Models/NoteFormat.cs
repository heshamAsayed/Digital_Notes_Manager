//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//using System.Drawing;

//namespace Digital_Notes_Manager.Models
//{
//    public class NoteFormat
//    {
//        [Key]
//        public int Id { get; set; }

//        [Required]
//        public string FontFamily { get; set; } = "Segoe UI";

//        [Required]
//        [Range(6, 72)]
//        public float FontSize { get; set; } = 12f;

//        // Font style flags
//        public bool IsBold { get; set; } = false;
//        public bool IsItalic { get; set; } = false;
//        public bool IsUnderline { get; set; } = false;
//        public bool IsStrikethrough { get; set; } = false;

//        [Required]
//        public Color TextColor { get; set; } = Color.Black;

//        [Required]
//        public Color BackColor { get; set; } = Color.White;

//        // The content of the note in RTF format (Rich Text Format)
//        public string? ContentRtf { get; set; }

//        // Navigation property to related notes
        
//        public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
//    }
//}
