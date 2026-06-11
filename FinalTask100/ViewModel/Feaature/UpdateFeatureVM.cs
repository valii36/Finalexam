using System.ComponentModel.DataAnnotations;

namespace FinalTask100.ViewModel.Feaature
{
    public class UpdateFeatureVM
    {
        [Required]
        public IFormFile? Image { get; set; }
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
