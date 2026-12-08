using System.ComponentModel.DataAnnotations;

namespace DAWeb_DBS.Models
{
    public class Images
    {
        public int Id { get; set; }

        [Required]
        public string Url { get; set; }

        public int PropertyId { get; set; }

        public Property? Property { get; set; }
    }
}

