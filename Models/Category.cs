using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TaskTracker.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set;}

        [Required]
        [StringLength(100, MinimumLength = 4)]
        [Column("Category Name")]
        public string Name { get; set; } = null!;

        public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
    }
}
