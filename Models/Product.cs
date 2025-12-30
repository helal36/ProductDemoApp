using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductDemoApp.Models
{
    // Represents a product entity/table (Spring: @Entity class)
    [Table("products")] // Maps to lowercase table name for PostgreSQL
    public class Product
    {
        [Key] // Marks Id as primary key
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Range(0, 1000000)]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(5)] // Multilingual code, e.g., en, bn
        public string LanguageCode { get; set; }
    }
}