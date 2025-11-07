using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneBookApp.Models
{
    public class ContactImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public byte[] ImageData { get; set; } = Array.Empty<byte>();

        [Required]
        public string ContentType { get; set; } = string.Empty;

        [Required]
        public string FileName { get; set; } = string.Empty;

        // Foreign key
        public int ContactId { get; set; }

        // Navigation property
        public virtual Contact Contact { get; set; } = null!;
    }
}