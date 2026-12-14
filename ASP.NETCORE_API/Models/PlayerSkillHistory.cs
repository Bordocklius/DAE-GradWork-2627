using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NETCORE_API.Models
{
    public class PlayerSkillHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public required int PlayerSkillId
        { get; set; }
        public PlayerSkill? PlayerSkill { get; set; }

        // Data properties
        public int GainedXP { get; set; }
        public DateTime OccurredAt { get; set; }
    }
}
