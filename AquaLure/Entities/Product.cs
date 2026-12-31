using System.ComponentModel.DataAnnotations;

namespace AquaLure.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$")]
        public string Slug { get; set; } = string.Empty;

        [Required, StringLength(150), MinLength(3)]
        public string Name { get; set; } = String.Empty;

        [Required, MaxLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Range(1,20)]
        public int Stages { get; set; }

        [Range(1,1000000)]
        public decimal Price { get; set; }

        [Range(0,1000000)]
        public int Stock { get; set; }

        public bool IsAvailable => Stock > 0;
    }
}
