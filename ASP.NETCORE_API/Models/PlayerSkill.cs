using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NETCORE_API.Models
{
    [Index(nameof(PlayerId), nameof(SkillId), IsUnique = true)]
    public class PlayerSkill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlayerSkillId { get; set; }

        public required int PlayerId { get; set; }
        public Player? Player { get; set; }

        public required int SkillId { get; set; }
        public Skill? Skill { get; set; }

        // Data properties
        public int CurrentLevel { get; set; }
        public int CurrentXP { get; set; }
        public int XPForNextLevel { get; set; }

        public List<PlayerSkillHistory>? PlayerSkillHistories { get; set; } 

    }
}
