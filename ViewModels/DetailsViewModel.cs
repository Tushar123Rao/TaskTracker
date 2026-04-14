using System.ComponentModel.DataAnnotations;

namespace TaskTracker.ViewModels
{
    public class DetailsViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 4)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(100, MinimumLength = 4)]
        public string Description { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        public DateOnly DueDate { get; set; }

        [Display(Name = "Completed")]
        public bool IsCompleted { get; set; }
    }
}
