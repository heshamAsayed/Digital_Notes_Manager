using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Digital_Notes_Manager.Models
{
    public class Note
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        // Store the content with full formatting in RTF
        [Required]
        public string ContentRtf { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }

        // Optional background image
        public byte[]? BackgroundImage { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [ForeignKey("Category")]
        public int? CategoryId { get; set; } 
        public virtual Category Category { get; set; } 
    }
}
