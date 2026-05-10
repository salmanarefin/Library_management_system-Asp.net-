using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class BookDTO
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        [Required]
        public string Isbn { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Range(1, 1000)]
        public int Quantity { get; set; }

        [Range(0, 1000)]
        public int AvailableQuantity { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }
    }
}