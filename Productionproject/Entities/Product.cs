using System.ComponentModel.DataAnnotations;

namespace Productionproject.Entities
{
    public class Product
    {
        [Key]
        public int ProjectId { get; set; }
        [Required(ErrorMessage ="project Name is required ")]
        [StringLength(100)]
        public string ProjectName { get; set; }
        
        [Range(2000, 2100, ErrorMessage = "Project Year is required")]
        public int Projectyear { get; set; }
        [Required(ErrorMessage = "Project Description is required")]
        [StringLength(500)]
        public string ProjectDescription { get; set; }
    }
}
