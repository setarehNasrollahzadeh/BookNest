using System.ComponentModel.DataAnnotations;

namespace BookNest.Client.Models.Categories
{
    public class CreateCategoryRequest
    {
        [Required(ErrorMessage = "Category title is required.")]
        [StringLength(100, ErrorMessage = "Category title cannot exceed 100 characters.")]
        public string Title { get; set; } = null!;
    }
}
