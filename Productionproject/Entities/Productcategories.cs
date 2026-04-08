using System.ComponentModel.DataAnnotations;

namespace Productionproject.Entities
{
    public class ProductCategories
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    }
}
