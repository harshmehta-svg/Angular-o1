using System.ComponentModel.DataAnnotations;

namespace backend.api.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Range(18, 120, ErrorMessage = "Age must be between 18 and 120")]
        public int Age { get; set; }

        public string City { get; set; }

        public string Occupation { get; set; }

        // Optional profile picture URL
        public string ProfilePictureUrl { get; set; }

        // Add a timestamp for when the user was created
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Add a timestamp for when the user was last updated
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Add a boolean property to indicate if the user is active
        public bool IsActive { get; set; } = true;
    }
}