using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digital_Notes_Manager.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        // Navigation property: One Category can have many Notes
        public virtual ICollection<Note> Notes { get; set; }


        [ForeignKey("User")]
        public int UserId { get; set; } 
        public virtual User User { get; set; }
    }
}
