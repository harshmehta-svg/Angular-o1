using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        // Constructor for easy initialization
        public User() { }

        // Constructor with parameters for easy initialization
        public User(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}