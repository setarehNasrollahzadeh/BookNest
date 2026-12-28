using System.ComponentModel.DataAnnotations;

namespace BookNest.Client.Models.Authors
{
    public class CreateAuthorRequest
    {
        [Required(ErrorMessage = "Author firstname is required.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Author firstname cannot contain only whitespace.")]
        [StringLength(100, ErrorMessage = "Author firstname cannot exceed 100 characters.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Author lastname is required.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Author lastname cannot contain only whitespace.")]
        [StringLength(100, ErrorMessage = "Author lastname cannot exceed 100 characters.")]
        public string LastName { get; set; } = null!;
    }
}
