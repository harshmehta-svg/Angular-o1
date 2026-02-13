using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class UserStaticData
    {
        [Key]
        public int Id { get; set; }
        public int GuildId { get; set; }
        public string UserId { get; set; }
        public string StaticData { get; set; }

        [ForeignKey("GuildId")]
        public virtual Guild Guild { get; set; }
    }
}