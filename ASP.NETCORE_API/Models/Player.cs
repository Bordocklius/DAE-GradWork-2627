using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NETCORE_API.Models
{
    public class Player
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlayerId { get; set; }

        [MaxLength(50)]
        public required string UserName { get; set; }

        public DateTime? LastLogin { get; set; }

        public List<PlayerSkill>? PlayerSkills { get; set; }
    }
}
