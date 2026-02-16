using System.ComponentModel.DataAnnotations;

namespace Angular_o1.Models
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

        public string Country { get; set; }

        [RegularExpression(@"^\d{3}-\d{2}-\d{4}$", ErrorMessage = "Invalid SSN format.  Must be in the format XXX-XX-XXXX.")]
        public string SSN { get; set; }

        public User() { } // Default constructor

        public User(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public User(int id, string name, string email, int age, string city, string country, string ssn)
        {
            Id = id;
            Name = name;
            Email = email;
            Age = age;
            City = city;
            Country = country;
            SSN = ssn;
        }
    }
}