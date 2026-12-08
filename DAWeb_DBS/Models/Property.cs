using System.ComponentModel.DataAnnotations;

namespace DAWeb_DBS.Models
{
    public class Property
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? Address { get; set; }

        [Range(0.01, 1000000000.00)]
        public decimal? Price { get; set; }

        public string? StatusName { get; set; }

        public DateTime PostedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }
        public bool IsApproved { get; set; } = false; // Mặc định chưa duyệt

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? ImageUrl { get; set; }

        public List<Images>? Images { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }

}

