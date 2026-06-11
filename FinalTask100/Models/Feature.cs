using System.ComponentModel.DataAnnotations;

namespace FinalTask100.Models
{
    public class Feature : BaseEntity
    {
        [Required]
        public string Image {  get; set; }
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }
        [Required]
        [MaxLength(120)]
        public string Description { get; set; }
        [Required]
        [MaxLength(200)]
        public string About { get; set; }
    }
}
