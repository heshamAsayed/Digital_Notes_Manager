using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using Digital_Notes_Manager.Valaidation;

namespace Digital_Notes_Manager.BuddyClasses
{
    internal class UserValidate
    {
        [StringLength(maximumLength:30,MinimumLength = 6)]
        [FullName]
        [Required]
        public string Name { get; set; }

        [EmailAddress]
        [Required]
        public string Email { get; set; }

        [StringLength(maximumLength:100,MinimumLength = 8)]
        [Password]
        [Required]
        public string Password { get; set; }

        [StringLength(maximumLength:13 , MinimumLength =11)]
        [Phone]
        public string? Phone { get; set; }

        [Url]
        [FileExtensions(Extensions = "jpg,jpeg,png,gif,bmp,tiff,webp,svg,ico")]
        public string? ImagePath { get; set; }
    }
}
